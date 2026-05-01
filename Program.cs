using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FootballOracleBot.Configuration;
using FootballOracleBot.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddUserSecrets<Program>();
    })
    .ConfigureServices((context, services) =>
    {
        services.Configure<BotOptions>(context.Configuration.GetSection("BotOptions"));
        services.AddSingleton<IOpenAIService, OpenAIService>();
        services.AddHostedService<TelegramBotHostedService>();
    })
    .Build();

await host.RunAsync();
