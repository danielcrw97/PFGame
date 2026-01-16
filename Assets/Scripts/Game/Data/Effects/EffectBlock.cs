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

        public bool HasAnyRelevantEffectsForTarget(EffectTargetIdentifier targetIdentifier)
        {
            return ListHasRelevantEffect(CritSuccessEffects, targetIdentifier) 
                || ListHasRelevantEffect(SuccessEffects, targetIdentifier) 
                || ListHasRelevantEffect(FailureEffects, targetIdentifier) 
                || ListHasRelevantEffect(CritFailureEffects, targetIdentifier);
        }

        bool ListHasRelevantEffect(List<ConditionalEffect> conditionalEffects, EffectTargetIdentifier targetIdentifier)
        {
            if (conditionalEffects == null)
                return false;

            foreach(ConditionalEffect conditionalEffect in conditionalEffects)
            {
                if (conditionalEffect.TargetIdentifier == EffectTargetIdentifier.All || conditionalEffect.TargetIdentifier == targetIdentifier)
                    return true;
            }

            return false;
        }
    }
}
