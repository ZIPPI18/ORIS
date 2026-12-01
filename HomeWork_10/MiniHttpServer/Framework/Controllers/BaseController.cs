using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;
    protected IUserSessionService SessionService { get; private set; } = null!;

    internal void Initialize(HttpListenerContext context) => Context = context;

    public void Initialize(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    protected IHttpResult Html(string content, int statusCode = 200) =>
        new HtmlResult(content, statusCode);

    protected IHttpResult Json(object? data, int statusCode = 200) =>
        new JsonResult(data, statusCode);
}
