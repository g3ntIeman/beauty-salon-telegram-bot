using BrowSalonBot.Services;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Добавляем конфигурацию для работы с PostgreSQL
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Регистрируем TelegramService как singleton (для DI)
        builder.Services.AddSingleton<TelegramService>();

        builder.Services.AddControllers();

        var app = builder.Build();

        app.UseAuthorization();

        app.MapControllers();

        // Запускаем Telegram polling вручную
        var telegramService = app.Services.GetRequiredService<TelegramService>();
        var cts = new CancellationTokenSource();
        telegramService.StartReceivingMessages(cts);

        // Останавливаем polling при shutdown приложения
        var appLifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
        appLifetime.ApplicationStopping.Register(() => telegramService.StopReceivingMessages(cts));

        app.Run();
    }
}