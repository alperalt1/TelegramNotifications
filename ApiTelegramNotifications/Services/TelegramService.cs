using System.Text;
using System.Web;
using ApiTelegramNotifications.Models;
using Microsoft.Extensions.Options;

namespace ApiTelegramNotifications.Services;

public class TelegramService: iTelegramService
{
    private readonly HttpClient _httpClient;
    private readonly TelegramOptions _options;
    private readonly ILogger<TelegramService> _logger;
    
    public TelegramService(HttpClient httpClient, IOptions<TelegramOptions> options,ILogger<TelegramService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendErrorNotificationAsync(ErrorPayload error, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(_options.BotToken) || string.IsNullOrEmpty(_options.ChatId))
        {
            _logger.LogWarning("Telegram BotToken y ChatId no estan configurados");
            return;
        }

        var messageBuilder = new StringBuilder();
        messageBuilder.AppendLine("🚨 <b>¡Alerta de Excepción!</b>\n");
        messageBuilder.AppendLine($"💻 <b>Origen:</b> <code>{HttpUtility.HtmlEncode(error.ApiName)}</code>");
        messageBuilder.AppendLine($"🌍 <b>Ambiente:</b> <code>{HttpUtility.HtmlEncode(error.Environment)}</code>");
        messageBuilder.AppendLine($"🕒 <b>Fecha:</b> <code>{error.Timestamp:yyyy-MM-dd HH:mm:ss} UTC</code>");
        messageBuilder.AppendLine($"❌ <b>Mensaje:</b> <code>{HttpUtility.HtmlEncode(error.Message)}</code>");
        
        if (!string.IsNullOrEmpty(error.StackTrace))
        {
            var stack = error.StackTrace.Length > 800 ? error.StackTrace[..800] + "..." : error.StackTrace;
            messageBuilder.AppendLine($"\n📜 <b>Stack Trace:</b>\n<pre>{HttpUtility.HtmlEncode(stack)}</pre>");
        }

        var telegramUrl = $"https://api.telegram.org/bot{_options.BotToken}/sendMessage";
        var body = new
        {
            chat_id = _options.ChatId,
            text = messageBuilder.ToString(),
            parse_mode = "HTML"
        };

        var response = await _httpClient.PostAsJsonAsync(telegramUrl, body, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Error al enviar a Telegram. Código: {Status}, Respuesta: {Response}", response.StatusCode, responseBody);
        }
    }
    
    private static string EscapeMarkdown(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Replace("_", "\\_")
            .Replace("*", "\\*")
            .Replace("[", "\\[")
            .Replace("]", "\\]")
            .Replace("(", "\\(")
            .Replace(")", "\\)")
            .Replace("~", "\\~")
            .Replace("`", "\\`")
            .Replace(">", "\\>")
            .Replace("#", "\\#")
            .Replace("+", "\\+")
            .Replace("-", "\\-")
            .Replace("=", "\\=")
            .Replace("|", "\\|")
            .Replace("{", "\\{")
            .Replace("}", "\\}")
            .Replace(".", "\\.")
            .Replace("!", "\\!");
    }
}