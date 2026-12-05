using MyHTTPServer.Models;

namespace MiniHttpServer.Repositories;

/// <summary>Доступ к данным Wiki через собственную ORM.</summary>
public sealed class WikiRepository
{
    private readonly IOrmContext _db;
    public WikiRepository(string connectionString) => _db = new OrmContext(connectionString);

    public Task<IReadOnlyList<GameDescription>> Description(CancellationToken ct = default) => _db.GetAllAsync<GameDescription>("GameDescriptions", ct);
    public Task<IReadOnlyList<GameCard>> Cards(CancellationToken ct = default) => _db.GetAllAsync<GameCard>("GameCards", ct);
    public Task<IReadOnlyList<GameRule>> Rules(CancellationToken ct = default) => _db.GetAllAsync<GameRule>("GameRules", ct);
    public Task<IReadOnlyList<User>> Users(CancellationToken ct = default) => _db.GetAllAsync<User>("Users", ct);

    public Task<int> AddDescription(GameDescription value, CancellationToken ct = default) => _db.InsertAsync("GameDescriptions", value, ct);
    public Task<int> UpdateDescription(int id, GameDescription value, CancellationToken ct = default) => _db.UpdateAsync("GameDescriptions", id, value, ct);
    public Task<int> DeleteDescription(int id, CancellationToken ct = default) => _db.DeleteAsync("GameDescriptions", id, ct);
    public Task<int> AddCard(GameCard value, CancellationToken ct = default) => _db.InsertAsync("GameCards", value, ct);
    public Task<int> UpdateCard(int id, GameCard value, CancellationToken ct = default) => _db.UpdateAsync("GameCards", id, value, ct);
    public Task<int> DeleteCard(int id, CancellationToken ct = default) => _db.DeleteAsync("GameCards", id, ct);
    public Task<int> AddRule(GameRule value, CancellationToken ct = default) => _db.InsertAsync("GameRules", value, ct);
    public Task<int> UpdateRule(int id, GameRule value, CancellationToken ct = default) => _db.UpdateAsync("GameRules", id, value, ct);
    public Task<int> DeleteRule(int id, CancellationToken ct = default) => _db.DeleteAsync("GameRules", id, ct);
}
