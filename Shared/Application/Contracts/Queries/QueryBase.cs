
namespace GameSessionService.Shared.Application.Contracts.Queries
{
    /// <summary>
    /// Represents a base for a queru.
    /// </summary>
    public abstract record QueryBase<TResult> : IQuery<TResult>
    {
        /// <summary>
        /// Gets the Id.
        /// </summary>
        /// <value>Id of the query.</value>
        public Guid RequestId => Guid.NewGuid();
    }
}
