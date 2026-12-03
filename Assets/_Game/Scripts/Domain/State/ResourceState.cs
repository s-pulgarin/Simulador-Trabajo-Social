using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class ResourceState
    {
        public string Id { get; } public string Status { get; } public ResourceState(string id, string status)
        {
            Id=id;
            Status=status;
        }
    }
}

