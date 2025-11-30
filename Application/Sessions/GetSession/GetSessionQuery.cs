using GameSessionService.Domain.Sessions;
using GameSessionService.Shared.Application.Contracts.Queries;

namespace GameSessionService.Application.Sessions.GetSession
{
    /// <summary>
    /// Represents a query for a get session.
    /// </summary>
    /// <param name="SessionId">The id of the session to query.</param>
    public record GetSessionQuery(Guid SessionId) : QueryBase<Session>;
}
