namespace MiniHttpServer.Framework.Attributes;

/// <summary>Помечает контроллер или действие, требующее аутентификации.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public sealed class AuthorizeAttribute : Attribute { }
