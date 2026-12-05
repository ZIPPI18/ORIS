namespace MyHTTPServer.Models;

/// <summary>Описание карты из колоды игры «Грешочки».</summary>
public class GameCard
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string Suit { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string Effect { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
}
