using PFGame.Character;
using PFGame.Combat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public struct ConditionOutput
    {
        public InvalidTargetReason InvalidReason;
        public bool Inverse;
    }

    public abstract class PFCondition
    {
        public bool Evaluate(EffectContext context)
        {
            ConditionOutput output = new ConditionOutput();
            return EvaluateInternal(context, ref output);
        }

        public bool Evaluate(EffectContext context, ref ConditionOutput output)
        {
            output.InvalidReason = GetInvalidReason();
            return EvaluateInternal(context, ref output);
        }

        protected abstract bool EvaluateInternal(EffectContext context, ref ConditionOutput conditionOutput);

        protected abstract InvalidTargetReason GetInvalidReason();
    }
}
