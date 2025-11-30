using GameSessionService.Domain.Sessions;

namespace GameSessionService.Application.Contracts
{
    /// <summary>
    /// Interface for the <see cref="Session"/> repository.
    /// </summary>
    public interface ISessionService
    {
        /// <summary>
        /// Inserts a <see cref="Session"/>.
        /// </summary>
        /// <param name="session">The session to insert.</param>
        /// <returns>An asynchronous operation containing a boolean depicting whether the insertion was successfull.</returns>
        Task<bool> TryInsert(Session session);

        /// <summary>
        /// Finds a <see cref="Session"/>.
        /// </summary>
        /// <param name="id">The session id.</param>
        /// <returns>An asynchronous operation containing the <see cref="Session"/> or null if no result.</returns>
        Task<Session?> Get(Guid id);
    }
}
