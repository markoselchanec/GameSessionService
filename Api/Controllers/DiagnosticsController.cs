using GameSessionService.Application.Sessions.GetSession;
using GameSessionService.Application.Sessions.StartSession;
using GameSessionService.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GameSessionService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosticsController : AppControllerBase
    {
        private readonly IMediator _mediator;
        public DiagnosticsController(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("perf-test")]
        public async Task<IActionResult> PerfTest([FromQuery] int iterations = 1000)
        {
            if (iterations <= 0) return BadRequest("Iterations must be greater than 0");

            var result = await _mediator.Send(new StartSessionCommand("player", "game"));
            var testId = result.SessionId;

            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < iterations; i++)
            {
                await this.TryExecuteQuery(new GetSessionQuery(testId));
            }

            stopwatch.Stop();

            var totalTime = stopwatch.Elapsed.TotalMilliseconds;
            var avgTime = totalTime / iterations;

            return Ok(new
            {
                Iterations = iterations,
                TotalDurationMs = totalTime,
                AverageDurationMs = avgTime
            });
        }
    }
}
