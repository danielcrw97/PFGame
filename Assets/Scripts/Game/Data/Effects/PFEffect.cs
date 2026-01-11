using Data;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
using PFGame.Dice;
using PFGame.Health;
using PFGame.Status;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PFGame.Data
{
    public struct EffectContext
    {
        public PFCharacter Source;
        public PFTarget Target;
        public int DamageDealt;
    }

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
                effectCharacter.HealthComponent.DealDamage((short)diceResult, DamageRoll.DamageType, DamageFlags);
            }
            else
            {
                GameLogger.LogWarning("PFEffectDealDamage::ApplyEffect - No character found for deal damage effect.");
            }

            DisplayDamagePopup(effectCharacter, diceResult);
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

    public class PFEffectSpawnProjectile : PFEffect
    {
        public AssetReferenceGameObject ProjectileRef;
        public PFEffect[] ProjectileEffects;

        public override void ApplyEffect(ref EffectContext context)
        {
            bool applyEffectsImmediately = false;

            AsyncOperationHandle<GameObject> asyncProjectileLoad = ProjectileRef.LoadAssetAsync();
            GameObject projectilePrefab = asyncProjectileLoad.WaitForCompletion();
            if(projectilePrefab != null)
            {
                GameObject projectileObject = GameObject.Instantiate(projectilePrefab);
                if (projectileObject.TryGetComponent<PFProjectile>(out PFProjectile projectile))
                {
                    projectile.InitProjectile(ProjectileEffects, context.Source, context.Target);
                }
                else
                {
                    applyEffectsImmediately = true;
                }
            }
            else
            {
                applyEffectsImmediately = true;
            }

            asyncProjectileLoad.Release();

            if (applyEffectsImmediately && ProjectileEffects != null)
            {
                // Failsafe - Apply projectile effects if we can't load the projectile
                foreach (PFEffect effect in ProjectileEffects)
                {
                    effect.ApplyEffect(ref context);
                }
            }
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
