using GameSessionService.Application.Contracts;
using GameSessionService.Domain.Sessions;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace GameSessionService.Application.Sessions.GetSession
{
    /// <summary>
    /// Represents a handler for a <see cref="GetSessionQuery"/>.
    /// </summary>
    /// <param name="MemoryCache">The memory cache.</param>
    /// <param name="SessionService">The session service.</param>
    /// <param name="HttpContextAccessor">The http context accessor.</param>
    public record GetSessionQueryHandler(
        IMemoryCache MemoryCache,
        ISessionService SessionService,
        IHttpContextAccessor HttpContextAccessor) : IRequestHandler<GetSessionQuery, Session>
    {
        private readonly IMemoryCache _memoryCache = MemoryCache;
        private readonly ISessionService _sessionService = SessionService;
        private readonly IHttpContextAccessor _httpContextAccessor = HttpContextAccessor;

        /// <summary>
        /// Handles a <see cref="GetSessionQuery"/>.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The session.</returns>
        /// <exception cref="ArgumentException">Session not found exception.</exception>
        public async Task<Session> Handle(GetSessionQuery request, CancellationToken cancellationToken)
        {
            string cacheKey = $"session-{request.SessionId}";
            var headers = _httpContextAccessor.HttpContext?.Response?.Headers;

            if (_memoryCache.TryGetValue(cacheKey, out Session? cachedSession))
            {
                if (cachedSession != null)
                {
                    if (headers != null) headers["X-Cache"] = "Hit";
                    return cachedSession;
                }
            }

            Session session = await _sessionService.Get(request.SessionId) ??
                throw new ArgumentException("Session not found");

            _memoryCache.Set(cacheKey, session, TimeSpan.FromSeconds(60));
            if (headers != null) headers["X-Cache"] = "Miss";

            return session!;
        }
    }
}
