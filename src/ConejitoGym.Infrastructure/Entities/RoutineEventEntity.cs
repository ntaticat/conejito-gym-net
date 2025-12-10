using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Entities
{
    public class RoutineEventEntity
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
