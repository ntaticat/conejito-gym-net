using ConejitoGym.Domain;
using ConejitoGym.Domain.Entities;
using ConejitoGym.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Commands.CreateExercise
{
    internal class CreateExerciseCommandHandler : IRequestHandler<CreateExerciseCommand, Guid>
    {
        private readonly IExerciseRepository _repository;

        public CreateExerciseCommandHandler(IExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateExerciseCommand request, CancellationToken cancellationToken)
        {
            var exerciseId = Guid.NewGuid();

            var exercise = new Exercise(
                exerciseId,
                request.Name,
                request.Description,
                request.Sets,
                request.Reps,
                request.ImageUrl
            );

            await _repository.AddAsync(exercise, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return exerciseId;
        }
    }
}
