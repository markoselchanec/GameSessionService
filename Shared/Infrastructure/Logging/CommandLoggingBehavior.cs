using GameSessionService.Shared.Application.Contracts.Commands;
using MediatR;
using Serilog.Context;
using ILogger = Serilog.ILogger;

namespace GameSessionService.Shared.Infrastructure.Logging
{
    /// <summary>
    /// Represents a behavior in the command processing pipeline responsible for logging command execution.
    /// </summary>
    /// <typeparam name="TRequest">The type of command being processed.</typeparam>
    /// <typeparam name="TResult">The type of result returned by the command.</typeparam>
    public sealed class CommandLoggingBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
        where TRequest : class, ICommand<TResult>
    {
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLoggingBehavior{T, TResult}"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public CommandLoggingBehavior(ILogger logger)
        {
            this._logger = logger;
        }

        /// <summary>
        /// Handles the logging of the executed command.
        /// </summary>
        /// <param name="request">The request for the command being logged.</param>
        /// <param name="next">The handler of the command being logged.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An asynchronous operation containing a representation of a null type.</returns>
        public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
        {
            using (LogContext.PushProperty("CorrelationId", request.RequestId))
            using (LogContext.PushProperty("RequestType", typeof(TRequest).Name))
            {
                try
                {
                    _logger.Information($"Executing command {request.GetType().Name} with CorrelationId {request.RequestId}");

                    var response = await next();

                    _logger.Information($"Command {request.GetType().Name} executed successfully with CorrelationId {request.RequestId}");

                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"Command {request.GetType().Name} failed with CorrelationId {request.RequestId}");
                    throw;
                }
            }
        }
    }
}
