using PFGame.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public enum EffectTargetIdentifier : sbyte
    {
        All,
        First,
        Second,
        Third,
        Fourth,
        Fifth,
        Sixth,
    }

    public struct ConditionalEffect
    {
        public PFCondition Condition;
        public PFEffect Effect;
        public EffectTargetIdentifier TargetIdentifier;
    }

    public struct ConditionalBasicDamage
    {
        public PFCondition Condition;
        public PFEffectDealDamage DamageEffect;
        public EffectTargetIdentifier TargetIdentifier;
    }
}
