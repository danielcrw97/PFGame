using PFGame.Character;
using PFGame.Rolls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public struct EffectContext
    {
        public PFCharacter Target;
        public PFCharacter Source;
    }

    public abstract class PFEffect
    {
        public abstract void ApplyEffect(EffectContext context);
    }

    public class PFEffectDealDamage : PFEffect
    {
        public DiceType DiceType;
        public byte NumDice;
        public int StaticDamageAmount;

        public override void ApplyEffect(EffectContext context)
        {
            
        }
    }

    public class PFEffectDealWeaponDamage : PFEffect
    {
        public byte NumExtraDamageDice;

        public override void ApplyEffect(EffectContext context)
        {

        }
    }
}
