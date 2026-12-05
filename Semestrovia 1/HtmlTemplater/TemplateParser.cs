using System.Collections;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace HtmlTemplater;

/// <summary>Разбирает переменные, условия и циклы HTML-шаблона.</summary>
public static class TemplateParser
{
    private static readonly Regex ForeachRegex = new(@"\$foreach\(\s*([\w.]+)\s*\)(.*?)\$endforeach", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex IfRegex = new(@"\$if\(\s*([\w.]+)\s*\)(.*?)\$endif", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex ValueRegex = new(@"\$\{\s*([\w.]+)\s*\}", RegexOptions.Compiled);
    private static readonly Regex ItemValueRegex = new(@"\$item\.([\w]+)", RegexOptions.Compiled);

    public static string Render(string htmlTemplate, object dataModel) => RenderInternal(htmlTemplate, dataModel, null);

    public static string ProcessIfConditions(string htmlTemplate, object dataModel) =>
        IfRegex.Replace(htmlTemplate, match => SelectCondition(match.Groups[1].Value, match.Groups[2].Value, dataModel, null));

    public static string ProcessForeach(string htmlTemplate, object dataModel) =>
        RenderForeach(htmlTemplate, dataModel, null);

    private static string RenderInternal(string template, object model, object? currentItem)
    {
        string result = RenderForeach(template, model, currentItem);
        result = IfRegex.Replace(result, match => SelectCondition(match.Groups[1].Value, match.Groups[2].Value, model, currentItem));
        result = ValueRegex.Replace(result, match => Encode(ReadPath(model, match.Groups[1].Value, currentItem)));
        result = ItemValueRegex.Replace(result, match => Encode(Read(currentItem, match.Groups[1].Value)));
        return result;
    }

    private static string RenderForeach(string template, object model, object? currentItem) =>
        ForeachRegex.Replace(template, match =>
        {
            object? value = ReadPath(model, match.Groups[1].Value, currentItem);
            if (value is not IEnumerable collection || value is string) return string.Empty;
            var output = new StringBuilder();
            foreach (object? element in collection)
                if (element != null) output.Append(RenderInternal(match.Groups[2].Value, model, element));
            return output.ToString();
        });

    private static string SelectCondition(string path, string body, object model, object? currentItem)
    {
        string[] branches = body.Split("$else", StringSplitOptions.None);
        return IsTruthy(ReadPath(model, path, currentItem))
            ? RenderInternal(branches[0], model, currentItem)
            : branches.Length > 1 ? RenderInternal(branches[1], model, currentItem) : string.Empty;
    }

    private static object? ReadPath(object? model, string path, object? currentItem)
    {
        object? current = model;
        string[] parts = path.Split('.', StringSplitOptions.RemoveEmptyEntries);
        int index = 0;
        if (parts.Length > 0 && parts[0].Equals("model", StringComparison.OrdinalIgnoreCase)) index++;
        if (parts.Length > 0 && parts[0].Equals("item", StringComparison.OrdinalIgnoreCase))
        {
            current = currentItem;
            index = 1;
        }
        for (; index < parts.Length; index++) current = Read(current, parts[index]);
        return current;
    }

    private static object? Read(object? source, string name)
    {
        if (source == null) return null;
        if (source is IDictionary dictionary)
        {
            foreach (DictionaryEntry entry in dictionary)
                if (string.Equals(Convert.ToString(entry.Key), name, StringComparison.OrdinalIgnoreCase)) return entry.Value;
        }
        return source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(property => property.CanRead && property.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.GetValue(source);
    }

    private static string Encode(object? value) => WebUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
    private static bool IsTruthy(object? value) => value switch
    {
        null => false,
        bool boolean => boolean,
        string text => !string.IsNullOrWhiteSpace(text),
        int number => number != 0,
        long number => number != 0,
        _ => true
    };
}
