using ConejitoGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Domain.Repositories
{
    public interface IRoutineRepository
    {
        Task<Routine?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task SaveAsync(Routine routine, CancellationToken cancellationToken);
    }
}
