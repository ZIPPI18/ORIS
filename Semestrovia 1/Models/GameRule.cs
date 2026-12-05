namespace MyHTTPServer.Models;

/// <summary>Отдельный раздел или этап правил игры «Грешочки».</summary>
public class GameRule
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int StepNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
}
