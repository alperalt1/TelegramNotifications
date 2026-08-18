using System.Threading.Channels;
using ApiTelegramNotifications.Models;
using ApiTelegramNotifications.Services;

namespace ApiTelegramNotifications.Workers;

public class TelegramQueueProcessor: BackgroundService
{
    private readonly Channel<ErrorPayload> _queue;
    private readonly iTelegramService _telegramService;
    private readonly ILogger<TelegramQueueProcessor> _logger;

    public TelegramQueueProcessor(
        iTelegramService telegramService, 
        Channel<ErrorPayload> queue,
        ILogger<TelegramQueueProcessor> logger)
    {
        _telegramService = telegramService;
        _queue = queue;
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Telegram Queue Processor iniciado.");

        await foreach (var error in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await _telegramService.SendErrorNotificationAsync(error, stoppingToken);
                await Task.Delay(1000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió una excepción al procesar la cola de Telegram.");
            }
        }
    }
}