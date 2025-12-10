using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Domain.Entities
{
    public class Exercise
    {
        public Exercise(Guid id, string name, string description, int sets, int reps, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty");
            }

            if (sets <= 0)
            {
                throw new ArgumentException("Sets must be positive");
            }

            if (reps <= 0)
            {
                throw new ArgumentException("Reps must be positive");
            }

            Id = id;
            Name = name;
            Description = description;
            Sets = sets;
            Reps = reps;
            ImageUrl = imageUrl;

        }

        public Guid Id { get; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int Sets { get; private set; }
        public int Reps { get; private set; }
        public string ImageUrl { get; private set; }
    }
}
