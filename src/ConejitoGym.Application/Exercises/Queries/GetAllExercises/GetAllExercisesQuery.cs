using ConejitoGym.Application.Exercises.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Queries.GetAllExercises
{
    public record GetAllExercisesQuery() : IRequest<List<ExerciseDto>>;
}
