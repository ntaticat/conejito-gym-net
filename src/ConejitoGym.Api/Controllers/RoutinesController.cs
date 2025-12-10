using ConejitoGym.Application.Routines.Commands.StartRoutine;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConejitoGym.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutinesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoutinesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartRoutine([FromBody] StartRoutineCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
