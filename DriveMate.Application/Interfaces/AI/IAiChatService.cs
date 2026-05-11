namespace DriveMate.Application.Interfaces.AI;

public interface IAiChatService
{
    Task<string> SendMessageAsync(string userId, string message, CancellationToken cancellationToken = default);
}




