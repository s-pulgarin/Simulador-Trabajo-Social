using System;
using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class CaseClock
    {
        public static int MinuteOfDay(int startMinuteOfDay, int elapsed)=>(int)(((long)startMinuteOfDay+elapsed)%1440);
        public static int Remaining(int durationMinutes, int elapsed)=>Math.Max(0, durationMinutes-elapsed);
        public IReadOnlyList<EventDef> EventsCrossed(IReadOnlyList<EventDef> events, int fromElapsed,
            int toElapsed, IEnumerable<string> firedEvents)
        {
            var fired=new HashSet<string>(firedEvents);
            return events.Where(e=>e.atElapsedMinute>fromElapsed&&e.atElapsedMinute<=toElapsed&&
                !fired.Contains(e.id)).OrderBy(e=>e.atElapsedMinute).ThenBy(e=>e.id,
                StringComparer.Ordinal).ToList().AsReadOnly();
        }
    }
}

