using ConejitoGym.Application.Exercises.Dtos;
using ConejitoGym.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Queries.GetOneExercise
{
    public class GetOneExerciseQueryHandler : IRequestHandler<GetOneExerciseQuery, ExerciseDto>
    {
        private readonly IExerciseRepository _repository;

        public GetOneExerciseQueryHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }
        public async Task<ExerciseDto> Handle(GetOneExerciseQuery request, CancellationToken cancellationToken)
        {
            var exercise = await _repository.GetByIdAsync(request.ExerciseId, cancellationToken);

            if (exercise == null)
            {
                throw new Exception("Excercise not found");
            }

            return new ExerciseDto
            (
                exercise.Id,
                exercise.Name,
                exercise.Sets,
                exercise.Reps,
                exercise.Description,
                exercise.ImageUrl
            );
        }
    }
}
