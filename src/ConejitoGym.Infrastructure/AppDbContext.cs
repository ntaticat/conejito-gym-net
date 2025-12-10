using ConejitoGym.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure
{
    public class AppDbContext: DbContext
    {
        public DbSet<RoutineEntity> Routines => Set<RoutineEntity>();
        public DbSet<ExerciseEntity> Exercises => Set<ExerciseEntity>();

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
    }
}
