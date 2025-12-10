using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Application.Exercises.Dtos
{
    public record ExerciseDto(
        Guid Id, string Name, int Sets, int Reps, string Description, string ImageUrl 
    );
}
