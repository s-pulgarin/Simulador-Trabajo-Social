using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public interface IConditionEvaluator
    {
        bool IsMet(ConditionDef condition, CaseSnapshot snapshot);
        bool AreAllMet(IReadOnlyList<ConditionDef> conditions, CaseSnapshot snapshot);
    }
}

