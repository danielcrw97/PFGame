using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public class PFConditionAnd : PFCondition
    {
        public List<PFCondition> Conditions;

        public override bool Evaluate(PFConditionContext context)
        {
            foreach (PFCondition condition in Conditions)
            {
                if (!condition.Evaluate(context))
                    return false;
            }

            return true;
        }
    }
}
