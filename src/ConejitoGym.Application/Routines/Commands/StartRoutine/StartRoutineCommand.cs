using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Routines.Commands.StartRoutine
{
    public record StartRoutineCommand(Guid RoutineId): IRequest<bool>;
}
