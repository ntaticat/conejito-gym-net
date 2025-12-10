using ConejitoGym.Domain.Entities;
using ConejitoGym.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Mappers
{
    public static class ExerciseMapper
    {
        public static Exercise ToDomain(ExerciseEntity entity)
        {
            return new Exercise(
                entity.Id,
                entity.Name,
                entity.Description,
                entity.Sets,
                entity.Reps,
                entity.ImageUrl
            );
        }

        public static ExerciseEntity ToEntity(Exercise exercise)
        {
            return new ExerciseEntity
            {
                Id = exercise.Id,
                Name = exercise.Name,
                Description = exercise.Description,
                Sets = exercise.Sets,
                Reps = exercise.Reps,
                ImageUrl = exercise.ImageUrl,
            };
        }
    }
}
