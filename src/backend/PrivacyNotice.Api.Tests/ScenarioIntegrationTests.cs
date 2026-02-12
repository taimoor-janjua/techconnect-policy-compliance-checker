using System.Text.Json;
using Moq;
using PrivacyNotice.Api.Models;
using PrivacyNotice.Api.Services;

namespace PrivacyNotice.Api.Tests;

public class ScenarioIntegrationTests
{
    private readonly InMemorySessionStore _sessionStore = new();

    [Theory]
    [InlineData("scenario-online-store.json")]
    [InlineData("scenario-saas-startup.json")]
    [InlineData("scenario-nonprofit.json")]
    public void Scenario_UserAnswers_AreWellFormed(string scenarioFile)
    {
        var scenario = LoadScenario(scenarioFile);

        Assert.NotNull(scenario);
        Assert.False(string.IsNullOrEmpty(scenario.Scenario));
        Assert.NotEmpty(scenario.UserAnswers);

        // Verify all 13 GDPR fields are covered
        Assert.Equal(13, scenario.UserAnswers.Count);
    }

    [Theory]
    [InlineData("scenario-online-store.json")]
    [InlineData("scenario-saas-startup.json")]
    [InlineData("scenario-nonprofit.json")]
    public void Scenario_ExpectedSections_ContainAllGdprFields(string scenarioFile)
    {
        var scenario = LoadScenario(scenarioFile);

        var requiredSections = new[]
        {
            "Who We Are",
            "Data Protection Officer",
            "What Personal Data We Collect",
            "How We Use Your Data",
            "Who We Share Your Data With",
            "International Data Transfers",
            "How Long We Keep Your Data",
            "Your Rights",
            "Automated Decision-Making",
            "How to Complain",
        };

        foreach (var section in requiredSections)
        {
            Assert.Contains(scenario.ExpectedNoticeSections,
                s => s.Contains(section, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Theory]
    [InlineData("scenario-online-store.json")]
    [InlineData("scenario-saas-startup.json")]
    [InlineData("scenario-nonprofit.json")]
    public void Scenario_CanReplayMessagesInSession(string scenarioFile)
    {
        var scenario = LoadScenario(scenarioFile);
        var session = _sessionStore.CreateSession();

        // Simulate replaying user answers into the session store
        foreach (var answer in scenario.UserAnswers)
        {
            _sessionStore.AddMessage(session.Id, "user", answer.Answer);
            _sessionStore.AddMessage(session.Id, "assistant", $"Got it — noted your {answer.Question}.");
        }

        var retrieved = _sessionStore.GetSession(session.Id)!;

        // 2 messages per answer (user + assistant)
        Assert.Equal(scenario.UserAnswers.Count * 2, retrieved.Messages.Count);

        // Verify all user messages are recorded
        var userMessages = retrieved.Messages.Where(m => m.Role == "user").ToList();
        Assert.Equal(scenario.UserAnswers.Count, userMessages.Count);
    }

    [Fact]
    public async Task ChatService_CanBeResolvedWithMock()
    {
        // Verify the IChatService interface can be mocked for testing
        var mockChatService = new Mock<IChatService>();
        mockChatService
            .Setup(s => s.GetCompletionAsync(It.IsAny<List<ChatMessage>>()))
            .ReturnsAsync("Hello! I'm your Privacy Notice Copilot.");

        var result = await mockChatService.Object.GetCompletionAsync([]);

        Assert.Contains("Privacy Notice Copilot", result);
    }

    [Fact]
    public async Task MockedChatService_GeneratesNoticeWithMarker()
    {
        var mockChatService = new Mock<IChatService>();
        mockChatService
            .Setup(s => s.GetCompletionAsync(It.IsAny<List<ChatMessage>>()))
            .ReturnsAsync("[NOTICE_READY]\n# Privacy Notice\n\n## 1. Who We Are\nTest Company Ltd");

        var result = await mockChatService.Object
            .GetCompletionAsync([new ChatMessage { Role = "user", Content = "Generate notice" }]);

        Assert.Contains("[NOTICE_READY]", result);
        Assert.Contains("Privacy Notice", result);
        Assert.Contains("Who We Are", result);
    }

    private static ScenarioData LoadScenario(string filename)
    {
        // Navigate from test bin directory up to the demo folder
        var projectRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        var demoPath = Path.Combine(projectRoot, "demo", filename);

        if (!File.Exists(demoPath))
        {
            // Try alternative path for local dev
            var altPath = Path.Combine(
                Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..", "..", "demo", filename);
            demoPath = Path.GetFullPath(altPath);
        }

        var json = File.ReadAllText(demoPath);
        return JsonSerializer.Deserialize<ScenarioData>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        })!;
    }
}

// Internal model for deserializing scenario JSON files
internal class ScenarioData
{
    public string Scenario { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<UserAnswer> UserAnswers { get; set; } = [];
    public List<string> ExpectedNoticeSections { get; set; } = [];
}

internal class UserAnswer
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
