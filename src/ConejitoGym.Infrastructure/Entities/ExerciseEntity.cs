using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Entities
{
    public class ExerciseEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Sets { get; set; }
        public int Reps { get; set; }
        public string ImageUrl { get; set; } = default!;
    }
}
