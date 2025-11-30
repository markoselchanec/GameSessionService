using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameSessionService.Shared.Api
{
    /// <summary>
    /// Base class for all controllers, aids in handling commands and queries
    /// code that is repeatedly used in most controllers.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class AppControllerBase : ControllerBase
    {
        private readonly IMediator _mediator;
        protected AppControllerBase(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Passes a command to Executor, forms an ok response on success.
        /// </summary>
        /// <param name="command">The command to be executed.</param>
        /// <returns>An IActionResult.</returns>
        protected async Task<IActionResult> TryExecuteCommand<TResponse>(IRequest<TResponse> command)
        {
            try
            {
                var result = await _mediator.Send(command);
                if (result is string id)
                {
                    return CreatedAtAction(nameof(TryExecuteQuery), new { id }, new { id });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem(ex);
            }
        }


        /// <summary>
        /// Passes a query to Executor, forms an ok response on success.
        /// </summary>
        /// <param name="query">The query to be executed.</param>
        /// <returns>An IActionResult.</returns>
        protected async Task<IActionResult> TryExecuteQuery<TResponse>(IRequest<TResponse> query)
        {
            try
            {
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem(ex);
            }
        }

        /// <summary>
        /// Handles an exception to a command or query.
        /// </summary>
        /// <param name="e">The exception.</param>
        /// <returns>An IActionResult.</returns>
        protected IActionResult Problem(Exception e)
        {
            return e switch
            {
                ArgumentException => BadRequest(new { Error = e.Message }),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." }),
            };
        }
    }
}
