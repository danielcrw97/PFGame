using PFGame.Combat;
using System;
using System.Collections.Generic;

namespace PFGame.Data
{
    public class PFConditionAnd : PFCondition
    {
        public List<PFCondition> Conditions;

        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput conditionOutput)
        {
            foreach (PFCondition condition in Conditions)
            {
                if (!condition.Evaluate(context, ref conditionOutput))
                    return false;
            }

            return true;
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.None;
        }
    }
}
