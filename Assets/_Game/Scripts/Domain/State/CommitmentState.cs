using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class CommitmentState
    {
        public string Id { get; } public string Status { get; } public CommitmentState(string id, string status)
        {
            Id=id;
            Status=status;
        }
    }
}

