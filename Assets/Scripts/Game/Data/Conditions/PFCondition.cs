using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public abstract class PFCondition
    {
        public abstract bool Evaluate(EffectContext context); 
    }
}
