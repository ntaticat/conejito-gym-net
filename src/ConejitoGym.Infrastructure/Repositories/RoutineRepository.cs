using ConejitoGym.Domain.Entities;
using ConejitoGym.Domain.Repositories;
using ConejitoGym.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Repositories
{
    public class RoutineRepository : IRoutineRepository
    {
        private readonly AppDbContext _context;

        public RoutineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Routine?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await _context.Routines
                .Include(r => r.Events)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            return entity == null ? null : RoutineMapper.ToDomain(entity);
        }

        public async Task SaveAsync(Routine routine, CancellationToken cancellationToken)
        {
            var entity = await _context.Routines
                .Include(r => r.Events)
                .FirstAsync(r => r.Id == routine.Id, cancellationToken);

            RoutineMapper.UpdateEntity(routine, entity);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
