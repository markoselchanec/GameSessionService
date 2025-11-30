using GameSessionService.Shared.Domain;

namespace GameSessionService.Application.Sessions.StartSession
{
    public record StartSessionResponse(Guid SessionId, DateTime StartedAt, SessionStatus Status);
}
