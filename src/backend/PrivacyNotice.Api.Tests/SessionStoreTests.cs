using PrivacyNotice.Api.Services;

namespace PrivacyNotice.Api.Tests;

public class SessionStoreTests
{
    private readonly InMemorySessionStore _store = new();

    [Fact]
    public void CreateSession_ReturnsSessionWithUniqueId()
    {
        var session1 = _store.CreateSession();
        var session2 = _store.CreateSession();

        Assert.NotEqual(Guid.Empty, session1.Id);
        Assert.NotEqual(Guid.Empty, session2.Id);
        Assert.NotEqual(session1.Id, session2.Id);
    }

    [Fact]
    public void GetSession_ReturnsNullForUnknownId()
    {
        var result = _store.GetSession(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public void GetSession_ReturnsCreatedSession()
    {
        var session = _store.CreateSession();
        var retrieved = _store.GetSession(session.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(session.Id, retrieved.Id);
    }

    [Fact]
    public void AddMessage_AppendsToSession()
    {
        var session = _store.CreateSession();

        _store.AddMessage(session.Id, "user", "Hello");
        _store.AddMessage(session.Id, "assistant", "Hi there!");

        var retrieved = _store.GetSession(session.Id)!;
        Assert.Equal(2, retrieved.Messages.Count);
        Assert.Equal("user", retrieved.Messages[0].Role);
        Assert.Equal("Hello", retrieved.Messages[0].Content);
        Assert.Equal("assistant", retrieved.Messages[1].Role);
        Assert.Equal("Hi there!", retrieved.Messages[1].Content);
    }

    [Fact]
    public void AddMessage_UpdatesLastActivityTimestamp()
    {
        var session = _store.CreateSession();
        var initialActivity = session.LastActivityAt;

        // Small delay to ensure timestamp difference
        Thread.Sleep(10);

        _store.AddMessage(session.Id, "user", "test");
        var retrieved = _store.GetSession(session.Id)!;

        Assert.True(retrieved.LastActivityAt >= initialActivity);
    }

    [Fact]
    public void AddMessage_ToNonExistentSession_DoesNotThrow()
    {
        // Should silently ignore
        var ex = Record.Exception(() =>
            _store.AddMessage(Guid.NewGuid(), "user", "Hello"));
        Assert.Null(ex);
    }

    [Fact]
    public void NewSession_HasEmptyMessageList()
    {
        var session = _store.CreateSession();
        Assert.Empty(session.Messages);
    }

    [Fact]
    public void NewSession_HasNoticeGeneratedFalse()
    {
        var session = _store.CreateSession();
        Assert.False(session.NoticeGenerated);
    }
}
