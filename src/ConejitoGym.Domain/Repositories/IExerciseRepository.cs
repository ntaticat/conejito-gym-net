using ConejitoGym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Domain.Repositories
{
    public interface IExerciseRepository
    {
        Task<List<Exercise>> GetAllAsync(CancellationToken cancellationToken);
        Task<Exercise?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task AddAsync(Exercise exercise, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
