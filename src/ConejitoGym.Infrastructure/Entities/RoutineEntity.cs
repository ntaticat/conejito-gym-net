using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Entities
{
    public class RoutineEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<RoutineEventEntity> Events { get; set; } = new();
    }
}
