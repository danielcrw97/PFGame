using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFConditionContext
    {
        public PFCharacter Source;
        public PFCharacter Target;
    }

    public abstract class PFCondition
    {
        public abstract bool Evaluate(PFConditionContext context); 
    }
}
