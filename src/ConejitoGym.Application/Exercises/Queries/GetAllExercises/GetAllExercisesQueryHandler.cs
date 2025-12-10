using ConejitoGym.Application.Exercises.Dtos;
using ConejitoGym.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Queries.GetAllExercises
{
    public class GetAllExercisesQueryHandler : IRequestHandler<GetAllExercisesQuery, List<ExerciseDto>>
    {
        private readonly IExerciseRepository _repository;

        public GetAllExercisesQueryHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ExerciseDto>> Handle(GetAllExercisesQuery request, CancellationToken cancellationToken)
        {
            var exercises = await _repository.GetAllAsync(cancellationToken);

            return exercises
                .Select(e => new ExerciseDto(e.Id, e.Name, e.Sets, e.Reps, e.Description, e.ImageUrl))
                .ToList();
        }
    }
}
