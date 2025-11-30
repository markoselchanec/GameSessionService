using MediatR;

namespace GameSessionService.Shared.Application.Contracts.Queries
{
    /// <summary>
    /// Represents a marker interface for a query,
    /// derived from IRequest in MediatR.
    /// Represents a marker interface for a query,
    /// derived from IRequest in MediatR.
    /// </summary>
    /// <typeparam name="TResult">The type of the result yielded by the query.</typeparam>
    public interface IQuery<out TResult> : IRequest<TResult>
    {
        /// <summary>
        /// Gets the Id.
        /// </summary>
        /// <value>Id of the query.</value>
        Guid RequestId { get; }
    }
}
