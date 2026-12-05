using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Repositories;

namespace MiniHttpServer.Controllers;

[Controller("auth")]
public sealed class SessionAuthController : BaseController
{
    private static readonly WikiRepository Repository = new(ConfigurationManager.Load("settings.json").ConnectionString);

    [Post]
    public async Task<IHttpResult> Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || !System.Text.RegularExpressions.Regex.IsMatch(login, @"^[A-Za-z0-9_]{3,40}$") || string.IsNullOrWhiteSpace(password) || password.Length > 200)
            return Json(new { success = false, message = "Введите логин и пароль." }, 400);

        var user = (await Repository.Users()).FirstOrDefault(x =>
            x.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) && x.IsActive && x.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase));
        if (user == null || password != user.Password)
            return Json(new { success = false, message = "Неверный логин или пароль." }, 401);

        string sessionId = SessionService.CreateSession(user.Id);
        Context.Response.SetCookie(new Cookie("sessionId", sessionId, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        });
        return Json(new { success = true, message = "Вход выполнен." });
    }

    [Post]
    public IHttpResult Logout()
    {
        SessionService.RemoveSession(Context.Request.Cookies["sessionId"]?.Value);
        Context.Response.SetCookie(new Cookie("sessionId", string.Empty, "/")
        {
            HttpOnly = true, Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        });
        return Json(new { success = true });
    }
}
