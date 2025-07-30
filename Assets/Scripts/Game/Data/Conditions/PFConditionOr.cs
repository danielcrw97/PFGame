using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "PFConditionOr", menuName = "Scriptable Objects/Conditions/ConditionOr")]
    public class PFConditionOr : PFCondition
    {
        public List<PFCondition> Conditions;

        public override bool Evaluate(PFConditionContext context)
        {
            if (Conditions.Count == 0)
                return true;

            foreach (PFCondition condition in Conditions)
            {
                if (condition.Evaluate(context))
                    return true;
            }

            return false;
        }
    }
}
