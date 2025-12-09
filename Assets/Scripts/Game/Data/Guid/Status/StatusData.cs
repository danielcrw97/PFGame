using System;
using System.Collections.Generic;
using UnityEngine.Localization;

namespace PFGame.Data
{
    [Flags]
    public enum StatusFlags
    {
        None = 0,
        IsRanked = 1 << 1,
        ReduceRankOnEndOfTurn = 1 << 2,
    }

    public struct StatusData
    {
        public LocalizedString Name;
        public bool IsRankedStatus;
        public List<PFModifier> Modifiers;
        public List<Guid> AddedActions;
    }
}
