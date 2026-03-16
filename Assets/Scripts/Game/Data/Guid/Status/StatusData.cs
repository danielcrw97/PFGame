using PFGame.Passive;
using PFGame.Status;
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
        ImmunityToActionsFromSource = 1 << 3,
        RemoveOnModifierApplied = 1 << 4,
        Invisible = 1 << 5,
    }
    
    [Serializable]
    public struct AppliesConditionData
    {
        public StatusSO ConditionRef;
        public int Rank;

        // can child conditions even have independent durations?
        //public bool removeWithSelf;
        //public bool duration;
    }

    public struct StatusData
    {
        public LocalizedString Name;
        public StatusFlags Flags;
        public PFModifier[] Modifiers;
        public PFPassive[] PassiveEffects; 
        public GuidObjectRef<ActionSO> ActionImmunity;
        public int MaxRank;
        
        public List<AppliesConditionData> _appliesConditions;

        public List<AppliesConditionData> AppliesConditions
        {
            get
            {
                _appliesConditions ??= new List<AppliesConditionData>();
                return _appliesConditions;
            }
        }
        
        
    }
}
