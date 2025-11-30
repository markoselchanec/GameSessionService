using GameSessionService.Shared.Application.Contracts.Queries;
using MediatR;
using Serilog.Context;
using ILogger = Serilog.ILogger;

namespace GameSessionService.Shared.Infrastructure.Logging
{
    /// <summary>
    /// Represents a behavior in the query processing pipeline responsible for logging query execution.
    /// </summary>
    /// <typeparam name="TRequest">The type of query being processed.</typeparam>
    /// <typeparam name="TResult">The type of result returned by the query.</typeparam>
    public sealed class QueryLoggingBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
        where TRequest : class, IQuery<TResult>
    {
        private readonly ILogger _logger;


        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLoggingBehavior{T, TResult}"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public QueryLoggingBehavior(ILogger logger)
        {
            this._logger = logger;
        }


        /// <summary>
        /// Handles the logging of the executed query.
        /// </summary>
        /// <param name="request">The request for the query being logged.</param>
        /// <param name="next">The handler of the query being logged.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An asynchronous operation containing the result of the executed query.</returns>
        public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
        {
            using (LogContext.PushProperty("CorrelationId", request.RequestId))
            using (LogContext.PushProperty("RequestType", typeof(TRequest).Name))
            {
                try
                {
                    _logger.Information($"Executing query {request.GetType().Name} with CorrelationId {request.RequestId}");

                    var response = await next();

                    _logger.Information($"query {request.GetType().Name} executed successfully with CorrelationId {request.RequestId}");

                    return response;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, $"query {request.GetType().Name} failed with CorrelationId {request.RequestId}");
                    throw;
                }
            }
        }
    }
}
