using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller("auth")]
public sealed class SessionAuthController : BaseController
{
    [Post]
    public IHttpResult Login(string login, string password)
    {
        const string testLogin = "student";
        const string testPassword = "test123";
        if (login != testLogin || password != testPassword)
            return new JsonResult(new { Success = false, Message = "Неверный логин или пароль" }, 401);

        string sessionId = SessionService.CreateSession(1);
        Context.Response.SetCookie(new Cookie("sessionId", sessionId, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        });
        return Json(new { Success = true, Message = "Вход выполнен" });
    }

    [Post]
    public IHttpResult Logout()
    {
        string? sessionId = Context.Request.Cookies["sessionId"]?.Value;
        SessionService.RemoveSession(sessionId);
        Context.Response.SetCookie(new Cookie("sessionId", string.Empty, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        });
        return Json(new { Success = true, Message = "Выход выполнен" });
    }
}
