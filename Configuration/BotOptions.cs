namespace FootballOracleBot.Configuration;

public class BotOptions
{
    public string TelegramBotToken { get; set; } = string.Empty;
    public string OpenAIApiKey { get; set; } = string.Empty;
    public string OpenAIModel { get; set; } = "gpt-3.5-turbo";
    public string SystemPrompt { get; set; } = string.Empty;
}