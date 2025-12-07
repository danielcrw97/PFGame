using System;
using System.Collections.Generic;
using UnityEngine.Localization;

namespace PFGame.Data
{
    public struct StatusData
    {
        public LocalizedString Name;
        public bool IsRankedStatus;
        public List<PFModifier> Modifiers;
        public List<Guid> AddedActions;
    }
}
