using PFGame.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Game.Data.Effects
{
    public struct ConditionalEffect
    {
        public PFCondition Condition;
        public PFEffect Effect;
    }
}
