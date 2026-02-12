using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using OpenAI.Chat;
using PrivacyNotice.Api.Models;

namespace PrivacyNotice.Api.Services;

public interface IChatService
{
    Task<string> GetCompletionAsync(List<Models.ChatMessage> conversationHistory);
}

public class AiFoundryChatService : IChatService
{
    private readonly AzureOpenAIClient _client;
    private readonly string _systemPrompt;
    private readonly string _modelId;
    private readonly ILogger<AiFoundryChatService> _logger;

    public AiFoundryChatService(IConfiguration configuration, ILogger<AiFoundryChatService> logger)
    {
        _logger = logger;

        var endpoint = configuration["AiFoundry:Endpoint"]
            ?? throw new InvalidOperationException("AiFoundry:Endpoint is not configured.");
        _modelId = configuration["AiFoundry:ModelId"] ?? "gpt-4o";

        // Use API key if provided, otherwise fall back to Entra ID (DefaultAzureCredential)
        var apiKey = configuration["AiFoundry:ApiKey"];
        if (!string.IsNullOrEmpty(apiKey))
        {
            _client = new AzureOpenAIClient(
                new Uri(endpoint),
                new AzureKeyCredential(apiKey));
            _logger.LogInformation("AI Foundry Chat Service initialized with API key auth");
        }
        else
        {
            _logger.LogInformation("Initializing with Azure CLI credential...");
            
            // Try Azure CLI credential first (most reliable for local development)
            var credential = new Azure.Identity.ChainedTokenCredential(
                new AzureCliCredential(),
                new DefaultAzureCredential(new DefaultAzureCredentialOptions
                {
                    ExcludeEnvironmentCredential = false,
                    ExcludeWorkloadIdentityCredential = false,
                    ExcludeAzureCliCredential = false,
                    ExcludeAzurePowerShellCredential = true,
                    ExcludeManagedIdentityCredential = false,
                    ExcludeSharedTokenCacheCredential = false,
                    ExcludeVisualStudioCredential = false,
                    ExcludeVisualStudioCodeCredential = false,
                    ExcludeInteractiveBrowserCredential = false
                })
            );
            
            _client = new AzureOpenAIClient(
                new Uri(endpoint),
                credential);
            _logger.LogInformation("AI Foundry Chat Service initialized with Entra ID authentication");
        }

        // Load the GDPR system prompt from the embedded file
        var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", "system-prompt.md");
        if (File.Exists(promptPath))
        {
            _systemPrompt = File.ReadAllText(promptPath);
        }
        else
        {
            // Fallback: try relative path (for development)
            var devPath = Path.Combine(Directory.GetCurrentDirectory(), "Prompts", "system-prompt.md");
            _systemPrompt = File.Exists(devPath)
                ? File.ReadAllText(devPath)
                : throw new FileNotFoundException("System prompt file not found.", promptPath);
        }

        _logger.LogInformation("AI Foundry Chat Service initialized with deployment: {ModelId}", _modelId);
    }

    public async Task<string> GetCompletionAsync(List<Models.ChatMessage> conversationHistory)
    {
        var chatClient = _client.GetChatClient(_modelId);

        var messages = new List<OpenAI.Chat.ChatMessage>
        {
            new SystemChatMessage(_systemPrompt)
        };

        // Add conversation history - convert from PrivacyNotice.Api.Models.ChatMessage to OpenAI.Chat.ChatMessage
        foreach (var msg in conversationHistory)    
        {
            switch (msg.Role.ToLowerInvariant())
            {
                case "user":
                    messages.Add(new UserChatMessage(msg.Content));
                    break;
                case "assistant":
                    messages.Add(new AssistantChatMessage(msg.Content));
                    break;  
            }
        }

        var options = new ChatCompletionOptions
        {
            Temperature = 0.7f,
            MaxOutputTokenCount = 2048
        };

        try
        {
            var response = await chatClient.CompleteChatAsync(messages, options);
            var assistantMessage = response.Value.Content[0].Text;
            return assistantMessage;
        }
        catch (RequestFailedException ex) when (ex.Status == 429)
        {
            _logger.LogWarning("Rate limited by Azure OpenAI. Retrying after delay...");
            await Task.Delay(TimeSpan.FromSeconds(2));

            var retryResponse = await chatClient.CompleteChatAsync(messages, options);
            return retryResponse.Value.Content[0].Text;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Azure OpenAI endpoint");
            throw;
        }
    }
}
