using GameSessionService.Shared.Application.Contracts.Commands;

namespace GameSessionService.Application.Sessions.StartSession
{
    /// <summary>
    /// Represents a command for session creation.
    /// </summary>
    /// <param name="PlayerId">The player id associated with the session.</param>
    /// <param name="GameId">The game id asssociated with the session.</param>
    public record StartSessionCommand(string PlayerId, string GameId) : CommandBase<StartSessionResponse>;
}
