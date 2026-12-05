using System.Text;

namespace HtmlTemplater;

/// <summary>Загружает шаблон и передаёт его обработку TemplateParser.</summary>
public sealed class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);
        return TemplateParser.Render(htmlTemplate, dataModel);
    }

    public string RenderFromFile(string filePath, object dataModel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        return RenderFromString(File.ReadAllText(filePath), dataModel);
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputFilePath);
        string result = RenderFromFile(inputFilePath, dataModel);
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputFilePath));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(outputFilePath, result, Encoding.UTF8);
        return result;
    }
}
