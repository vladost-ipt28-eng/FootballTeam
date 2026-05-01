using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using FootballOracleBot.Configuration;

namespace FootballOracleBot.Services;

public class TelegramBotHostedService : IHostedService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<TelegramBotHostedService> _logger;

    public TelegramBotHostedService(
        IOptions<BotOptions> options, 
        IOpenAIService openAIService, 
        ILogger<TelegramBotHostedService> logger)
    {
        _botClient = new TelegramBotClient(options.Value.TelegramBotToken);
        _openAIService = openAIService;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
        _botClient.StartReceiving(HandleUpdateAsync, HandleErrorAsync, receiverOptions, cancellationToken);
        _logger.LogInformation("Футбольний Оракул успішно запущений!");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Зупинка бота...");
        return Task.CompletedTask;
    }

    private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is not { } message || message.Text is not { } messageText) return;

        var chatId = message.Chat.Id;
        _logger.LogInformation($"Запит від {chatId}: {messageText}");

        if (messageText == "/start")
        {
            // У версії 22+ використовується SendMessage замість SendTextMessageAsync
            await botClient.SendMessage(chatId, "Привіт! Я Ексцентричний Футбольний Оракул 🔮\nНапиши мені назви двох команд, і я передбачу рахунок та розкажу, який абсурд станеться на полі!", cancellationToken: cancellationToken);
            return;
        }

        // Прибрали закінчення Async
        await botClient.SendDice(chatId, emoji: "⚽", cancellationToken: cancellationToken);
        await botClient.SendChatAction(chatId, ChatAction.Typing, cancellationToken: cancellationToken);

        string response = await _openAIService.GetMatchPredictionAsync(messageText);
        
        // Знову SendMessage
        await botClient.SendMessage(chatId, response, parseMode: ParseMode.Markdown, cancellationToken: cancellationToken);
    }

    private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError($"Помилка Telegram: {exception.Message}");
        return Task.CompletedTask;
    }
}