using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;

public sealed class OrmContext : IOrmContext
{
    private readonly string _connectionString;
    public OrmContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(string tableName, CancellationToken cancellationToken = default) where T : class, new()
    {
        string table = Quote(tableName);
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand($"SELECT * FROM {table}", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var properties = WritableProperties(typeof(T));
        var columns = Enumerable.Range(0, reader.FieldCount).ToDictionary(index => reader.GetName(index), index => index, StringComparer.OrdinalIgnoreCase);
        var result = new List<T>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = new T();
            foreach (var property in properties)
            {
                if (!columns.TryGetValue(property.Name, out int ordinal)) continue;
                object? raw = await reader.IsDBNullAsync(ordinal, cancellationToken) ? null : reader.GetValue(ordinal);
                if (raw == null) { if (!property.PropertyType.IsValueType || Nullable.GetUnderlyingType(property.PropertyType) != null) property.SetValue(entity, null); continue; }
                Type target = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                object value = target.IsInstanceOfType(raw) ? raw : target.IsEnum ? Enum.ToObject(target, raw) : Convert.ChangeType(raw, target, CultureInfo.InvariantCulture);
                property.SetValue(entity, value);
            }
            result.Add(entity);
        }
        return result;
    }

    public async Task<int> InsertAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var properties = WritableProperties(typeof(T)).Where(p => p.Name != "Id").ToArray();
        if (properties.Length == 0) throw new InvalidOperationException("У модели нет свойств для добавления.");
        string columns = string.Join(", ", properties.Select(p => Quote(p.Name)));
        string parameters = string.Join(", ", properties.Select((_, i) => $"@p{i}"));
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand($"INSERT INTO {Quote(tableName)} ({columns}) VALUES ({parameters})", connection);
        AddParameters(command, properties, entity);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> UpdateAsync<T>(string tableName, int id, T entity, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var properties = WritableProperties(typeof(T)).Where(p => p.Name != "Id").ToArray();
        if (properties.Length == 0) throw new InvalidOperationException("У модели нет свойств для обновления.");
        string set = string.Join(", ", properties.Select((p, i) => $"{Quote(p.Name)} = @p{i}"));
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand($"UPDATE {Quote(tableName)} SET {set} WHERE \"Id\" = @id", connection);
        AddParameters(command, properties, entity);
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> DeleteAsync(string tableName, int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand($"DELETE FROM {Quote(tableName)} WHERE \"Id\" = @id", connection);
        command.Parameters.AddWithValue("id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static PropertyInfo[] WritableProperties(Type type) => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.CanWrite && p.SetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0).ToArray();

    private static void AddParameters<T>(NpgsqlCommand command, PropertyInfo[] properties, T entity)
    {
        for (int i = 0; i < properties.Length; i++)
        {
            object? value = properties[i].GetValue(entity);
            var parameter = new NpgsqlParameter($"p{i}", value ?? DBNull.Value);
            if (value == null) parameter.NpgsqlDbType = GetDbType(properties[i].PropertyType);
            command.Parameters.Add(parameter);
        }
    }

    private static NpgsqlDbType GetDbType(Type propertyType)
    {
        Type type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (type == typeof(string)) return NpgsqlDbType.Varchar;
        if (type == typeof(int)) return NpgsqlDbType.Integer;
        if (type == typeof(bool)) return NpgsqlDbType.Boolean;
        if (type == typeof(DateTime)) return NpgsqlDbType.TimestampTz;
        return NpgsqlDbType.Unknown;
    }

    private static string Quote(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !Regex.IsMatch(identifier, @"^[A-Za-z_][A-Za-z0-9_]*$"))
            throw new ArgumentException("Недопустимое имя SQL-идентификатора.", nameof(identifier));
        return $"\"{identifier}\"";
    }
}
