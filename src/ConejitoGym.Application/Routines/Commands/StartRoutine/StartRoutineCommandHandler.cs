using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using ConejitoGym.Domain.Repositories;

namespace ConejitoGym.Application.Routines.Commands.StartRoutine
{
    public class StartRoutineCommandHandler : IRequestHandler<StartRoutineCommand, bool>
    {
        private readonly IRoutineRepository _repository;

        public StartRoutineCommandHandler(IRoutineRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(StartRoutineCommand request, CancellationToken cancellationToken)
        {
            var routine = await _repository.GetByIdAsync(request.RoutineId, cancellationToken);

            if (routine == null)
                return false;

            routine.Start();

            await _repository.SaveAsync(routine, cancellationToken);

            return true;
        }
    }
}
