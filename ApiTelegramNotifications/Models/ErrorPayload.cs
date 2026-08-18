namespace ApiTelegramNotifications.Models;

public record ErrorPayload(
    string ApiName,
    string Environment,
    string Message,
    string? StackTrace,
    DateTime Timestamp
    );