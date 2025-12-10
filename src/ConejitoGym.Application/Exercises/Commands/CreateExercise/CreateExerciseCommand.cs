using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Commands.CreateExercise
{
    public record CreateExerciseCommand(
        string Name,
        string Description,
        int Sets,
        int Reps,
        string ImageUrl
    ) : IRequest<Guid>;
}
