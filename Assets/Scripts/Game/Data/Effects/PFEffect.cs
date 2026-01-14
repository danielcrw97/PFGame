using Data;
using PFGame.Character;
using PFGame.Debug;
using PFGame.Dice;
using PFGame.Health;
using PFGame.Status;
using System;
using UnityEngine;

namespace PFGame.Data
{
    public abstract class PFEffect
    {
        public ContextualCharacterEnum CharacterEnum;

        public abstract void ApplyEffect(ref EffectContext context);

        protected PFCharacter GetEffectCharacter(ref EffectContext context)
        {
            return CharacterEnum == ContextualCharacterEnum.Source ? context.Source : context.Target.CharacterTarget;
        }
    }

    public class PFEffectDealDamage : PFEffect
    {
        public struct DamageContext
        {
            public DamageType DamageType;
            public int DamageAmount;
            public DamageFlags DamageFlags;
        }
        
        public DamageRoll DamageRoll;
        public DamageFlags DamageFlags;

        public override void ApplyEffect(ref EffectContext context)
        {
            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            int diceResult = diceManager.RollDice(DamageRoll.DiceRoll, out int diceNumber);

            if (DamageFlags.HasFlag(DamageFlags.DealDouble))
                diceResult = diceResult * 2;

            PFCharacter effectCharacter = GetEffectCharacter(ref context);
            if(effectCharacter)
            {
                context.DamageDealt += diceResult;
                DamageContext damageContext = new DamageContext
                    {   DamageType = DamageRoll.DamageType, 
                        DamageAmount = context.DamageDealt, 
                        DamageFlags = DamageFlags };
                effectCharacter.HealthComponent.DealDamage(damageContext);
            }
            else
            {
                GameLogger.LogWarning("PFEffectDealDamage::ApplyEffect - No character found for deal damage effect.");
            }

            DisplayDamagePopup(effectCharacter, context.DamageDealt);
        }

        void DisplayDamagePopup(PFCharacter character, int damage)
        {
            // TODO - Maybe put this somewhere else
            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.DamageResult.Spawn(character.GetPosAtTopOfCharacter(), damage, character.transform);
        }
    }

    public class PFEffectDealWeaponDamage : PFEffect
    {
        public byte NumExtraDamageDice;

        public override void ApplyEffect(ref EffectContext context)
        {

        }
    }

    public class PFEffectApplyStatus : PFEffect
    {
        public GuidObjectRef<StatusSO> StatusGuid;
        public PFDuration Duration;
        public byte Rank;

        public override void ApplyEffect(ref EffectContext context)
        {
            if (StatusGuid.GetGuid() == Guid.Empty)
                return;

            PFCharacter character = GetEffectCharacter(ref context);
            if (!character || !character.TryGetComponent<PFStatusComponent>(out PFStatusComponent targetStatus))
                return;

            targetStatus.AddStatus(StatusGuid.GetGuid(), context.Source, Duration, Rank);
        }
    }
}
