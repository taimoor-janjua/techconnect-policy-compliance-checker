namespace PrivacyNotice.Api.Models;

public class StartChatResponse
{
    public Guid SessionId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ChatMessageRequest
{
    public Guid SessionId { get; set; }
    public string UserMessage { get; set; } = string.Empty;
}

public class ChatMessageResponse
{
    public string Message { get; set; } = string.Empty;
    public bool IsNoticeReady { get; set; }
    public int QuestionsAnswered { get; set; }
    public int TotalQuestions { get; set; }
}

public class GenerateNoticeRequest
{
    public Guid SessionId { get; set; }
}

public class GenerateNoticeResponse
{
    public string Notice { get; set; } = string.Empty;
    public string Format { get; set; } = "markdown";
}

public class ConversationHistoryResponse
{
    public Guid SessionId { get; set; }
    public List<ChatMessage> Messages { get; set; } = [];
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
