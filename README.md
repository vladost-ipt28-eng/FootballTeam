# Football Oracle Telegram Bot

## Опис проєкту
Telegram-бот "Ексцентричний футбольний віщун". Генерує вигаданий рахунок та абсурдний, гумористичний сценарій матчу між двома командами.
Проєкт демонструє керування бізнес-логікою застосунку через `System Prompt` мовної моделі.

## Архітектура та стек технологій
- **Мова:** C# 12 / .NET 8
- **Парадігми:** Background Service, Dependency Injection, Options Pattern.
- **Інтеграції:** Telegram Bot API, OpenAI API.
- **Безпека:** `.NET User Secrets` для захисту API-ключів.

## Інструкція із запуску
1. Встановіть токени локально за допомогою User Secrets:
   `dotnet user-secrets init`
   `dotnet user-secrets set "BotOptions:TelegramBotToken" "YOUR_TELEGRAM_TOKEN"`
   `dotnet user-secrets set "BotOptions:OpenAIApiKey" "YOUR_OPENAI_KEY"`
2. Запустіть застосунок: `dotnet run`