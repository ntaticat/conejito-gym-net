using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Domain.Entities
{
    public class RoutineEvent
    {
        public RoutineEvent(string type, DateTime timestamp)
        {
            Type = type;
            Timestamp = timestamp;
        }

        public string Type { get; }
        public DateTime Timestamp { get; }
    }
}
