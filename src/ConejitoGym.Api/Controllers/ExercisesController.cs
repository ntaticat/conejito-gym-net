using ConejitoGym.Application.Exercises.Commands.CreateExercise;
using ConejitoGym.Application.Exercises.Queries.GetAllExercises;
using ConejitoGym.Application.Exercises.Queries.GetOneExercise;
using ConejitoGym.Application.Exercises.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ConejitoGym.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExercisesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateExercise([FromBody] CreateExerciseCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetOne), new { id }, null);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExerciseDto>> GetOne(Guid id)
        {
            var result = await _mediator.Send(new GetOneExerciseQuery(id));
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<ExerciseDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllExercisesQuery());
            return Ok(result);
        }
    }
}
