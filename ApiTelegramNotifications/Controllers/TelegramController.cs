using System.Threading.Channels;
using ApiTelegramNotifications.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ApiTelegramNotifications.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelegramController: ControllerBase
{
    private readonly Channel<ErrorPayload> _queue;
    private readonly TelegramOptions _options;
    
    public TelegramController(Channel<ErrorPayload> queue, IOptions<TelegramOptions> options)
    {
        _queue = queue;
        _options = options.Value;
    }

    [HttpPost]
    public async Task<IActionResult> reportarcamila([FromBody] ErrorPayload payload)
    {
        if (!Request.Headers.TryGetValue("X-Api-Key", out var extractedKey) || extractedKey != _options.ApiKey)
        {
            return Unauthorized(new { message = "API Key inválida o no proporcionada." });
        }

        if (string.IsNullOrWhiteSpace(payload.Message) || string.IsNullOrWhiteSpace(payload.ApiName))
        {
            return BadRequest(new { message = "El Payload debe incluir ApiName y Message." });
        }
        await _queue.Writer.WriteAsync(payload);
        return Ok(new { success = true, message = "Error recibido y encolado." });
    }
    
}