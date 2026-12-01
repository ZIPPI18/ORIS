using System.Collections.Concurrent;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Services.Authentication;

/// <summary>Хранит пользовательские сеансы в памяти процесса.</summary>
public sealed class UserSessionService : IUserSessionService
{
    private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();
    private readonly TimeSpan _sessionLifetime;

    public UserSessionService() : this(TimeSpan.FromMinutes(30)) { }

    public UserSessionService(TimeSpan sessionLifetime)
    {
        if (sessionLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(sessionLifetime));
        _sessionLifetime = sessionLifetime;
    }

    public string CreateSession(int userId)
    {
        string sessionId = Guid.NewGuid().ToString("N");
        var info = new SessionInfo(userId, DateTimeOffset.UtcNow.Add(_sessionLifetime));
        if (!_sessions.TryAdd(sessionId, info))
            throw new InvalidOperationException("Не удалось создать уникальный сеанс.");
        return sessionId;
    }

    public int? GetUserId(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId) ||
            !_sessions.TryGetValue(sessionId, out var session))
            return null;

        if (session.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            _sessions.TryRemove(sessionId, out _);
            return null;
        }
        return session.UserId;
    }

    public void RemoveSession(string? sessionId)
    {
        if (!string.IsNullOrWhiteSpace(sessionId))
            _sessions.TryRemove(sessionId, out _);
    }

    private sealed record SessionInfo(int UserId, DateTimeOffset ExpiresAt);
}
