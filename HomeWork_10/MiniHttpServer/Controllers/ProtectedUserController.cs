using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller("user")]
public sealed class ProtectedUserController : BaseController
{
    [Get]
    [Authorize]
    public IHttpResult Profile() => Html("<h1>Личный кабинет</h1>");
}
