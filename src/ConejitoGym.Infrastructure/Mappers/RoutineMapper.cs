using ConejitoGym.Domain.Entities;
using ConejitoGym.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConejitoGym.Infrastructure.Mappers
{
    public static class RoutineMapper
    {
        public static Routine ToDomain(RoutineEntity e)
            => new(e.Id, e.Name);

        public static void UpdateEntity(Routine routine, RoutineEntity entity)
        {
            entity.Id = routine.Id;
            entity.Name = routine.Name;

            entity.Events = routine.Events
                .Select(ev => new RoutineEventEntity
                {
                    Type = ev.Type,
                    Timestamp = ev.Timestamp
                }).ToList();
        }
    }
}
