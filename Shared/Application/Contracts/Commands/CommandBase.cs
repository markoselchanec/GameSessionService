using MediatR;

namespace GameSessionService.Shared.Application.Contracts.Commands
{
    /// <summary>
    /// Represents a base for a command.
    /// </summary>
    public abstract record CommandBase<TResponse> : ICommand<TResponse>
    {       
        /// <summary>
        /// Gets the Id.
        /// </summary>
        /// <value>ID of the command.</value>
        public Guid RequestId => Guid.NewGuid();
    }
}
