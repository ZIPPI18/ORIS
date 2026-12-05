using System.Text.RegularExpressions;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Repositories;
using MyHTTPServer.Models;

namespace MiniHttpServer.Controllers;

[Controller("admin")]
[Authorize]
public sealed class AdminController : BaseController
{
    private static readonly WikiRepository Repository = new(ConfigurationManager.Load("settings.json").ConnectionString);
    private static bool ValidText(string value, int max) => !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= max;
    private static bool ValidTitle(string value) => Regex.IsMatch(value ?? "", @"^[\p{L}\p{N}\s«»„“.,:;!?()\-—]+$");
    private static bool ValidImagePath(string value) => string.IsNullOrWhiteSpace(value) || Regex.IsMatch(value, @"^/[A-Za-z0-9_./-]*$");

    [Get]
    public async Task<IHttpResult> Description() => Json(await Repository.Description());
    [Get]
    public async Task<IHttpResult> Cards() => Json(await Repository.Cards());
    [Get]
    public async Task<IHttpResult> Rules() => Json((await Repository.Rules()).OrderBy(x => x.StepNumber));

    [Post]
    public async Task<IHttpResult> AddDescription(string title, string shortDescription, string content, string imagePath = "")
    {
        if (!ValidText(title, 200) || !ValidTitle(title) || !ValidText(shortDescription, 500) || !ValidText(content, 10000) || !ValidImagePath(imagePath))
            return Json(new { success = false, message = "Проверьте заголовок и текст описания игры." }, 400);
        await Repository.AddDescription(new GameDescription { Title = title.Trim(), ShortDescription = shortDescription.Trim(), Content = content.Trim(), ImagePath = imagePath, CreatedAt = DateTime.UtcNow });
        return Json(new { success = true, message = "Описание игры сохранено." });
    }

    [Post]
    public async Task<IHttpResult> UpdateDescription(int id, string title, string shortDescription, string content, string imagePath = "")
    {
        if (id <= 0 || !ValidText(title, 200) || !ValidTitle(title) || !ValidText(shortDescription, 500) || !ValidText(content, 10000) || !ValidImagePath(imagePath)) return Json(new { success = false, message = "Некорректные данные." }, 400);
        await Repository.UpdateDescription(id, new GameDescription { Title = title.Trim(), ShortDescription = shortDescription.Trim(), Content = content.Trim(), ImagePath = imagePath, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        return Json(new { success = true });
    }
    [Post]
    public async Task<IHttpResult> DeleteDescription(int id) => id <= 0 ? Json(new { success = false }, 400) : Json(new { success = await Repository.DeleteDescription(id) > 0 });

    [Post]
    public async Task<IHttpResult> AddCard(string name, string cardType, string suit, string value, string effect, string imagePath = "")
    {
        suit ??= string.Empty;
        value = value?.Trim() ?? string.Empty;
        if (!ValidText(name, 120) || !ValidTitle(name) || !ValidText(cardType, 50) || !ValidText(effect, 1000) || suit.Length > 100 || !Regex.IsMatch(value, @"^(?:[1-7]|1-7)?$") || !ValidImagePath(imagePath)) return Json(new { success = false, message = "Проверьте поля карты. Значение: число от 1 до 7 или диапазон 1-7." }, 400);
        await Repository.AddCard(new GameCard { Name = name.Trim(), CardType = cardType.Trim(), Suit = suit.Trim(), Value = string.IsNullOrEmpty(value) ? null : value, Effect = effect.Trim(), ImagePath = imagePath });
        return Json(new { success = true });
    }
    [Post]
    public async Task<IHttpResult> UpdateCard(int id, string name, string cardType, string suit, string value, string effect, string imagePath = "")
    {
        suit ??= string.Empty;
        value = value?.Trim() ?? string.Empty;
        if (id <= 0 || !ValidText(name, 120) || !ValidTitle(name) || !ValidText(cardType, 50) || !ValidText(effect, 1000) || suit.Length > 100 || !Regex.IsMatch(value, @"^(?:[1-7]|1-7)?$") || !ValidImagePath(imagePath)) return Json(new { success = false, message = "Проверьте поля карты. Значение: число от 1 до 7 или диапазон 1-7." }, 400);
        await Repository.UpdateCard(id, new GameCard { Name = name.Trim(), CardType = cardType.Trim(), Suit = suit.Trim(), Value = string.IsNullOrEmpty(value) ? null : value, Effect = effect.Trim(), ImagePath = imagePath });
        return Json(new { success = true });
    }
    [Post]
    public async Task<IHttpResult> DeleteCard(int id) => id <= 0 ? Json(new { success = false }, 400) : Json(new { success = await Repository.DeleteCard(id) > 0 });

    [Post]
    public async Task<IHttpResult> AddRule(string title, int stepNumber, string description, string imagePath = "")
    {
        if (!ValidText(title, 200) || !ValidTitle(title) || !ValidText(description, 10000) || stepNumber < 1 || !ValidImagePath(imagePath)) return Json(new { success = false, message = "Проверьте поля правила." }, 400);
        await Repository.AddRule(new GameRule { Title = title.Trim(), StepNumber = stepNumber, Description = description.Trim(), ImagePath = imagePath });
        return Json(new { success = true });
    }
    [Post]
    public async Task<IHttpResult> UpdateRule(int id, string title, int stepNumber, string description, string imagePath = "")
    {
        if (id <= 0 || !ValidText(title, 200) || !ValidTitle(title) || !ValidText(description, 10000) || stepNumber < 1 || !ValidImagePath(imagePath)) return Json(new { success = false, message = "Проверьте поля правила." }, 400);
        await Repository.UpdateRule(id, new GameRule { Title = title.Trim(), StepNumber = stepNumber, Description = description.Trim(), ImagePath = imagePath });
        return Json(new { success = true });
    }
    [Post]
    public async Task<IHttpResult> DeleteRule(int id) => id <= 0 ? Json(new { success = false }, 400) : Json(new { success = await Repository.DeleteRule(id) > 0 });
}
