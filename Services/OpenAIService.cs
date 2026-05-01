using Microsoft.Extensions.Options;
using OpenAI.Chat;
using FootballOracleBot.Configuration;

namespace FootballOracleBot.Services;

public class OpenAIService : IOpenAIService
{
    private readonly ChatClient _chatClient;
    private readonly string _systemPrompt;

    public OpenAIService(IOptions<BotOptions> options)
    {
        _chatClient = new ChatClient(options.Value.OpenAIModel, options.Value.OpenAIApiKey);
        _systemPrompt = options.Value.SystemPrompt;
    }

    public async Task<string> GetMatchPredictionAsync(string userText)
    {
        try
        {
            List<ChatMessage> messages = new()
            {
                new SystemChatMessage(_systemPrompt),
                new UserChatMessage(userText)
            };

            ChatCompletion completion = await _chatClient.CompleteChatAsync(messages);
            return completion.Content[0].Text;
        }
        catch (Exception ex)
        {
            return $"Ой, моя кришталева куля розбилася (Помилка API): {ex.Message}";
        }
    }
}