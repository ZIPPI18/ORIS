using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Framework.UnitTests;

[TestClass]
public sealed class UserSessionServiceTests
{
    [TestMethod]
    public void CreateSession_ReturnsSessionForUser()
    {
        var service = new UserSessionService();
        string id = service.CreateSession(42);
        Assert.AreEqual(42, service.GetUserId(id));
    }

    [TestMethod]
    public void GetUserId_EmptyOrUnknownSession_ReturnsNull()
    {
        var service = new UserSessionService();
        Assert.IsNull(service.GetUserId(null));
        Assert.IsNull(service.GetUserId(""));
        Assert.IsNull(service.GetUserId("unknown"));
    }

    [TestMethod]
    public void GetUserId_ExpiredSession_ReturnsNull()
    {
        var service = new UserSessionService(TimeSpan.FromMilliseconds(1));
        string id = service.CreateSession(7);
        Thread.Sleep(20);
        Assert.IsNull(service.GetUserId(id));
    }

    [TestMethod]
    public void RemoveSession_InvalidatesSession()
    {
        var service = new UserSessionService();
        string id = service.CreateSession(3);
        service.RemoveSession(id);
        Assert.IsNull(service.GetUserId(id));
    }

    [TestMethod]
    public void CreateSession_CreatesUniqueIdentifiers()
    {
        var service = new UserSessionService();
        var ids = Enumerable.Range(0, 100).Select(_ => service.CreateSession(1)).ToArray();
        Assert.AreEqual(ids.Length, ids.Distinct().Count());
    }

    [TestMethod]
    public void AuthorizeAttribute_CanBeAppliedToClassAndMethod()
    {
        Assert.IsTrue(typeof(AuthorizeAttribute).GetCustomAttribute<AttributeUsageAttribute>()!
            .ValidOn.HasFlag(AttributeTargets.Class | AttributeTargets.Method));
        Assert.IsNotNull(typeof(ProtectedSample).GetCustomAttribute<AuthorizeAttribute>());
        Assert.IsNotNull(typeof(ProtectedSample).GetMethod(nameof(ProtectedSample.Action))!
            .GetCustomAttribute<AuthorizeAttribute>());
    }

    [TestMethod]
    public void ControllerWithoutAuthorizeAttribute_IsNotMarkedProtected()
    {
        Assert.IsNull(typeof(PublicSample).GetCustomAttribute<AuthorizeAttribute>());
        Assert.IsNull(typeof(PublicSample).GetMethod(nameof(PublicSample.Action))!
            .GetCustomAttribute<AuthorizeAttribute>());
    }


    [TestMethod]
    public void Authorization_AllowsRequestWithValidSession()
    {
        var service = new UserSessionService();
        string id = service.CreateSession(9);
        var handler = new ControllersHandler(service);
        var method = typeof(ProtectedSample).GetMethod(nameof(ProtectedSample.Action))!;
        Assert.IsTrue(handler.IsAuthorized(id, typeof(ProtectedSample), method));
    }

    [TestMethod]
    public void Authorization_RejectsRequestWithoutValidSession()
    {
        var service = new UserSessionService();
        var handler = new ControllersHandler(service);
        var method = typeof(ProtectedSample).GetMethod(nameof(ProtectedSample.Action))!;
        Assert.IsFalse(handler.IsAuthorized(null, typeof(ProtectedSample), method));
        Assert.IsFalse(handler.IsAuthorized("unknown", typeof(ProtectedSample), method));
    }

    private sealed class ProtectedSample
    {
        [Authorize] public void Action() { }
    }

    private sealed class PublicSample
    {
        public void Action() { }
    }
}
