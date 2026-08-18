namespace ApiTelegramNotifications.Models;

public class TelegramOptions
{
    public const string SectionName = "Telegram";
    public string BotToken { get; set; } = string.Empty;
    public string ChatId { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}