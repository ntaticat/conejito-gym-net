using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Domain.Entities
{
    public class Routine
    {
        private readonly List<RoutineEvent> _events = new();

        public Routine(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public Guid Id { get; }
        public string Name { get; private set; }

        public IReadOnlyCollection<RoutineEvent> Events => _events.AsReadOnly();

        public void Start()
        {
            _events.Add(new RoutineEvent("Started", DateTime.UtcNow));
        }
    }
}
