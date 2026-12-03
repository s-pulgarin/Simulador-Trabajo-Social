using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class PendingEvent
    {
        public string Id { get; } public string Text { get; } public int ElapsedMinutes { get; } public PendingEvent(string id, string text, int minute)
        {
            Id=id;
            Text=text;
            ElapsedMinutes=minute;
        }
    }
}

