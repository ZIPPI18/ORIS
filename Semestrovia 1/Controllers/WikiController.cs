using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Repositories;
using MiniHttpServer.Framework.Configuration;
using HtmlTemplater;

namespace MiniHttpServer.Controllers;

[Controller("wiki")]
public sealed class WikiController : BaseController
{
    private static readonly WikiRepository Repository = new(ConfigurationManager.Load("settings.json").ConnectionString);
    private static readonly IHtmlTemplateRenderer Renderer = new HtmlTemplateRenderer();

    [Get]
    public async Task<IHttpResult> HomePage()
    {
        var descriptions = await Repository.Description();
        var rules = (await Repository.Rules()).OrderBy(x => x.StepNumber).ToArray();
        string path = Path.Combine(AppContext.BaseDirectory, "Templates", "Wiki", "Home.html");
        string html = Renderer.RenderFromFile(path, new
        {
            Descriptions = descriptions,
            Rules = rules,
            HasDescriptions = descriptions.Count > 0,
            HasRules = rules.Length > 0
        });
        return Html(html);
    }

    [Get]
    public async Task<IHttpResult> CardsPage(string search = "")
    {
        var allCards = await Repository.Cards();
        var cards = string.IsNullOrWhiteSpace(search)
            ? allCards
            : allCards.Where(card =>
                card.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) ||
                card.CardType.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) ||
                card.Suit.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) ||
                card.Effect.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToArray();

        string path = Path.Combine(AppContext.BaseDirectory, "Templates", "Wiki", "Cards.html");
        string html = Renderer.RenderFromFile(path, new
        {
            Cards = cards,
            HasCards = cards.Count > 0,
            Search = search
        });
        return Html(html);
    }
}
