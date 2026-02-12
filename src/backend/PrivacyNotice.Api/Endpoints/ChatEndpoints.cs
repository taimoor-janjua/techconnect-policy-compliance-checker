using Microsoft.AspNetCore.Mvc;
using PrivacyNotice.Api.Models;
using PrivacyNotice.Api.Services;

namespace PrivacyNotice.Api.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/chat").WithTags("Chat");

        group.MapPost("/start", StartChat)
            .WithName("StartChat")
            .WithOpenApi();

        group.MapPost("/message", SendMessage)
            .WithName("SendMessage")
            .WithOpenApi();

        group.MapPost("/generate", GenerateNotice)
            .WithName("GenerateNotice")
            .WithOpenApi();

        group.MapGet("/{sessionId}/history", GetHistory)
            .WithName("GetHistory")
            .WithOpenApi();
    }

    private static async Task<IResult> StartChat(
        [FromServices] ISessionStore sessionStore,
        [FromServices] IChatService chatService)
    {
        var session = sessionStore.CreateSession();

        // Get the initial greeting from the AI
        var greeting = await chatService.GetCompletionAsync(session.Messages);
        sessionStore.AddMessage(session.Id, "assistant", greeting);

        return Results.Ok(new StartChatResponse
        {
            SessionId = session.Id,
            Message = greeting
        });
    }

    private static async Task<IResult> SendMessage(
        [FromBody] ChatMessageRequest request,
        [FromServices] ISessionStore sessionStore,
        [FromServices] IChatService chatService)
    {
        var session = sessionStore.GetSession(request.SessionId);
        if (session is null)
            return Results.NotFound(new { error = "Session not found. Please start a new chat." });

        // Add user message
        sessionStore.AddMessage(request.SessionId, "user", request.UserMessage);

        // Get AI response
        var updatedSession = sessionStore.GetSession(request.SessionId)!;
        var response = await chatService.GetCompletionAsync(updatedSession.Messages);

        // Add assistant response
        sessionStore.AddMessage(request.SessionId, "assistant", response);

        var isNoticeReady = response.Contains("[NOTICE_READY]");

        return Results.Ok(new ChatMessageResponse
        {
            Message = response,
            IsNoticeReady = isNoticeReady,
            QuestionsAnswered = CountAnsweredQuestions(updatedSession),
            TotalQuestions = 13
        });
    }

    private static async Task<IResult> GenerateNotice(
        [FromBody] GenerateNoticeRequest request,
        [FromServices] ISessionStore sessionStore,
        [FromServices] IChatService chatService)
    {
        var session = sessionStore.GetSession(request.SessionId);
        if (session is null)
            return Results.NotFound(new { error = "Session not found." });

        // Ask the AI to generate the final notice
        sessionStore.AddMessage(request.SessionId, "user",
            "Please generate my complete privacy notice now. Include all the information I've provided. Format it professionally in Markdown.");

        var updatedSession = sessionStore.GetSession(request.SessionId)!;
        var notice = await chatService.GetCompletionAsync(updatedSession.Messages);

        sessionStore.AddMessage(request.SessionId, "assistant", notice);
        session.NoticeGenerated = true;

        // Strip the [NOTICE_READY] marker if present
        var cleanNotice = notice.Replace("[NOTICE_READY]", "").Trim();

        return Results.Ok(new GenerateNoticeResponse
        {
            Notice = cleanNotice,
            Format = "markdown"
        });
    }

    private static IResult GetHistory(
        Guid sessionId,
        [FromServices] ISessionStore sessionStore)
    {
        var session = sessionStore.GetSession(sessionId);
        if (session is null)
            return Results.NotFound(new { error = "Session not found." });

        return Results.Ok(new ConversationHistoryResponse
        {
            SessionId = session.Id,
            Messages = session.Messages
        });
    }

    private static int CountAnsweredQuestions(ConversationSession session)
    {
        // Simple heuristic: count user messages (each answer ≈ one question answered)
        return session.Messages.Count(m => m.Role == "user");
    }
}
