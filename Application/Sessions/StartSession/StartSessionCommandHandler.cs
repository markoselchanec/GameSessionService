using GameSessionService.Application.Contracts;
using GameSessionService.Domain.Sessions;
using MediatR;

namespace GameSessionService.Application.Sessions.StartSession
{
    /// <summary>
    /// Represents a handler for a <see cref="StartSessionCommand"/>.
    /// </summary>
    /// <param name="SessionService">The session service.</param>
    public record StartSessionCommandHandler(
        ISessionService SessionService) : IRequestHandler<StartSessionCommand, StartSessionResponse>
    {
        private readonly ISessionService _sessionService = SessionService;

        /// <summary>
        /// Handles a <see cref="StartSessionCommand"/>.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">An exception in case of duplicate insertion.</exception>
        public async Task<StartSessionResponse> Handle(StartSessionCommand request, CancellationToken cancellationToken)
        {
            var session = new Session(request.RequestId, request.PlayerId, request.GameId);

            var created = await _sessionService.TryInsert(session);

            if (created)
            {
                return new StartSessionResponse(session.Id, DateTime.Now, session.Status);
            }

            var existingSession = await _sessionService.Get(request.RequestId);


            if (existingSession != null)
            {
                return new StartSessionResponse(existingSession.Id, DateTime.Now, existingSession.Status);
            }

            throw new InvalidOperationException($"Session {request.RequestId} conflict detected.");
        }
    }
}
