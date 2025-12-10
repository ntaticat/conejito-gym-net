using ConejitoGym.Domain.Entities;
using ConejitoGym.Domain.Repositories;
using ConejitoGym.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Repositories
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly AppDbContext _context;

        public ExerciseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Exercise exercise, CancellationToken cancellationToken)
        {
            var entity = ExerciseMapper.ToEntity(exercise);
            await _context.AddAsync(entity);
        }

        public async Task<List<Exercise>> GetAllAsync(CancellationToken cancellationToken)
        {
            var exercisesEntities = await _context.Exercises.ToListAsync(cancellationToken);
            return exercisesEntities.Select(ExerciseMapper.ToDomain).ToList();
        }

        public async Task<Exercise?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var exerciseEntity = await _context.Exercises.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            return exerciseEntity is null ? null : ExerciseMapper.ToDomain(exerciseEntity);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
