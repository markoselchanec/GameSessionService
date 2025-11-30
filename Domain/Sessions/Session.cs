using GameSessionService.Shared.Domain;

namespace GameSessionService.Domain.Sessions
{
    /// <summary>
    /// Represents a record of an initiated game session.
    /// </summary>
    /// <param name="id">The id of the session.</param>
    /// <param name="playerId">The player id associated with the session.</param>
    /// <param name="gameId">The game id associated with the session.</param>
    public class Session(Guid id, string playerId, string gameId)
    {
        /// <summary>
        /// Gets or Sets the Id.
        /// </summary>
        public Guid Id { get; set; } = id;

        /// <summary>
        /// Gets or Sets the PlayerId
        /// </summary>
        public string PlayerId { get; set; } = playerId;

        /// <summary>
        /// Gets or Sets the GameId.
        /// </summary>
        public string GameId { get; set; } = gameId;

        /// <summary>
        /// Gets or Sets the Status.
        /// </summary>
        public SessionStatus Status { get; set; } = SessionStatus.Active;
    }
}
