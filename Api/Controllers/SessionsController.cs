using GameSessionService.Application.Sessions.GetSession;
using GameSessionService.Application.Sessions.StartSession;
using GameSessionService.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameSessionService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionsController : AppControllerBase
    {
        public SessionsController(IMediator mediator) : base(mediator)
        {
        }

        [Consumes("application/json")]
        [Produces("application/json")]
        [HttpPost]
        [Route("start")]
        public async Task<IActionResult> Start([FromBody] StartSessionCommand obj)
        {
            return await TryExecuteCommand(obj);
        }

        [Produces("application/json")]
        [HttpGet]
        [Route("{sessionId}")]
        public async Task<IActionResult> Start(Guid sessionId)
        {
            return await TryExecuteQuery(new GetSessionQuery(sessionId));
        }
    }
}
