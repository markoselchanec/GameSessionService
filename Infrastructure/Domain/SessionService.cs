using GameSessionService.Application.Contracts;
using GameSessionService.Domain.Sessions;
using System.Collections.Concurrent;

namespace GameSessionService.Infrastructure.Domain
{
    public class SessionService : ISessionService
    {
        private readonly ConcurrentDictionary<Guid, Session> _sessions = new();

        /// <inheritdoc/>
        public Task<bool> TryInsert(Session session)
        {
            return Task.FromResult(_sessions.TryAdd(session.Id, session));
        }

        /// <inheritdoc/>
        public Task<Session?> Get(Guid id)
        {
            _sessions.TryGetValue(id, out var session);
            return Task.FromResult(session);
        }
    }
}
