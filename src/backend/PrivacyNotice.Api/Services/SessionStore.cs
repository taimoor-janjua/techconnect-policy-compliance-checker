using System.Collections.Concurrent;
using PrivacyNotice.Api.Models;

namespace PrivacyNotice.Api.Services;

public class ConversationSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<ChatMessage> Messages { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    public bool NoticeGenerated { get; set; }
}

public interface ISessionStore
{
    ConversationSession CreateSession();
    ConversationSession? GetSession(Guid sessionId);
    void AddMessage(Guid sessionId, string role, string content);
}

public class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<Guid, ConversationSession> _sessions = new();

    public ConversationSession CreateSession()
    {
        var session = new ConversationSession();
        _sessions[session.Id] = session;
        return session;
    }

    public ConversationSession? GetSession(Guid sessionId)
    {
        _sessions.TryGetValue(sessionId, out var session);
        return session;
    }

    public void AddMessage(Guid sessionId, string role, string content)
    {
        if (_sessions.TryGetValue(sessionId, out var session))
        {
            session.Messages.Add(new ChatMessage
            {
                Role = role,
                Content = content,
                Timestamp = DateTime.UtcNow
            });
            session.LastActivityAt = DateTime.UtcNow;
        }
    }
}
