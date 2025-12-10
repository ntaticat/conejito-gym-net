using ConejitoGym.Application.Exercises.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Queries.GetOneExercise
{
    public record GetOneExerciseQuery (Guid ExerciseId) : IRequest<ExerciseDto>;
}
