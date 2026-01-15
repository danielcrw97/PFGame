using PFGame.Data;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PFGame.Data
{
    public struct EffectBlock
    {
        public List<ConditionalEffect> CritSuccessEffects;
        public List<ConditionalEffect> SuccessEffects;
        public List<ConditionalEffect> FailureEffects;
        public List<ConditionalEffect> CritFailureEffects;
        public List<ConditionalEffect> CommonEffects;

        public bool HasNonCommonEffects()
        {
            return !CritSuccessEffects.IsNullOrEmpty() || !SuccessEffects.IsNullOrEmpty() || !FailureEffects.IsNullOrEmpty() || !CritFailureEffects.IsNullOrEmpty();
        }
    }
}
