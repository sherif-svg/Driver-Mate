using System.Security.Claims;
using DriveMate.Application.Common;
using DriveMate.Application.Interfaces.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DriveMate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatbotController : ControllerBase
{
    private readonly IAiChatService _aiChatService;

    public ChatbotController(IAiChatService aiChatService)
    {
        _aiChatService = aiChatService;
    }

    public record ChatRequest(string Message);

    [HttpPost("message")]
    public async Task<IActionResult> Send([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? "anonymous";
        var response = await _aiChatService.SendMessageAsync(userId, request.Message, cancellationToken);
        return Ok(ApiResponse<string>.Ok(response));
    }
}




