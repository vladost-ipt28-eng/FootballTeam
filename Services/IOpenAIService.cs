namespace FootballOracleBot.Services;

public interface IOpenAIService
{
    Task<string> GetMatchPredictionAsync(string userText);
}