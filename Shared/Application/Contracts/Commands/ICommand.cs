using MediatR;

namespace GameSessionService.Shared.Application.Contracts.Commands
{
    /// <summary>
    /// Represents a marker interface for a command,
    /// derived from IRequest in MediatR.
    /// Represents a marker interface for a command,
    /// derived from IRequest in MediatR.
    /// </summary>
    /// <typeparam name="TResult">The type of the result yielded by the command.</typeparam>
    public interface ICommand<out TResult> : IRequest<TResult>
    {
        /// <summary>
        /// Gets the Id.
        /// </summary>
        /// <value>Id of the command.</value>
        Guid RequestId { get; }
    }
}
