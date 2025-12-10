using PFGame.Character;
using PFGame.Dice;
using PFGame.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public abstract class PFEffect
    {
        public ContextualCharacterEnum characterEnum;

        public abstract void ApplyEffect(CheckContext context);

        protected PFCharacter GetEffectCharacter(CheckContext context)
        {
            return characterEnum == ContextualCharacterEnum.Source ? context.Source : context.Target.CharacterTarget;
        }
    }

    public class PFEffectDealDamage : PFEffect
    {
        public DiceType DiceType;
        public byte NumDice;
        public int StaticDamageAmount;

        public override void ApplyEffect(CheckContext context)
        {
            
        }
    }

    public class PFEffectDealWeaponDamage : PFEffect
    {
        public byte NumExtraDamageDice;

        public override void ApplyEffect(CheckContext context)
        {

        }
    }

    public class PFEffectApplyStatus : PFEffect
    {
        public GuidObjectRef<StatusSO> StatusGuid;
        public PFDuration Duration;
        public byte Rank;

        public override void ApplyEffect(CheckContext context)
        {
            if (StatusGuid.GetGuid() == Guid.Empty)
                return;

            PFCharacter character = GetEffectCharacter(context);
            if (!character || !character.TryGetComponent<PFStatusComponent>(out PFStatusComponent targetStatus))
                return;

            targetStatus.AddStatus(StatusGuid.GetGuid(), context.Source, Duration, Rank);
        }
    }
}
