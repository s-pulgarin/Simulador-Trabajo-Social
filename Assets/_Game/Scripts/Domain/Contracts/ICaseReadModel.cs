using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public interface ICaseReadModel
    {
        CaseSnapshot GetSnapshot();
        event Action<CaseSnapshot> StateChanged;
    }
}

