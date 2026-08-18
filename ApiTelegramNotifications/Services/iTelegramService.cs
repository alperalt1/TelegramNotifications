using ApiTelegramNotifications.Models;

namespace ApiTelegramNotifications.Services;

public interface iTelegramService
{
    Task SendErrorNotificationAsync(ErrorPayload error, CancellationToken cancellationToken = default);
}