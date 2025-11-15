using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace BrowSalonBot.Services
{
    public class TelegramService
    {
        private readonly TelegramBotClient _botClient;

        public TelegramService(IConfiguration configuration)
        {
            var botToken = configuration["TelegramBot:Token"]
                ?? throw new InvalidOperationException("Telegram bot token is not configured.");
            var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            _botClient = new TelegramBotClient(botToken, httpClient);
        }

        // Метод для отправки сообщений пользователю
        public async Task SendMessageAsync(long chatId, string message)
        {
            await _botClient.SendMessage(new ChatId(chatId), message);  // Используем SendMessage для совместимости с v22+
        }

        // Метод для обработки сообщений от пользователей
        public void StartReceivingMessages(CancellationTokenSource cts)
        {
            Console.WriteLine("Starting Telegram polling...");  // Для дебага
            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>()  // Получать все типы обновлений
            };

            _botClient.StartReceiving(
                HandleUpdateAsync,
                HandlePollingErrorAsync,
                receiverOptions,
                cts.Token
            );
            Console.WriteLine("Polling started successfully.");  // Для дебага
        }

        // Обработчик обновлений
        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Received update: {update.Type}");  // Для дебага
            if (update.Message?.Text == null) return;

            try
            {
                string text = update.Message.Text.ToLower();
                if (text.Contains("привет"))
                {
                    await SendMessageAsync(update.Message.Chat.Id, "Привет! Как я могу помочь тебе сегодня?");
                }
                // Здесь можно добавить логику для других команд и интеграцию с PostgreSQL
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling update: {ex.Message}");
            }
        }

        // Обработчик ошибок polling
        private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Polling error: {exception.Message}");
            return Task.CompletedTask;
        }

        // Остановить получение сообщений
        public void StopReceivingMessages(CancellationTokenSource cts)
        {
            cts.Cancel();
        }
    }
}