using PFGame.Combat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public class PFConditionOr : PFCondition
    {
        public List<PFCondition> Conditions;

        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput output)
        {
            if (Conditions.Count == 0)
                return true;

            foreach (PFCondition condition in Conditions)
            {
                if (condition.Evaluate(context, ref output))
                    return true;
            }

            return false;
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.None;
        }
    }
}
