using Data;
using NUnit.Framework;
using NUnit.Framework.Internal;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
using PFGame.Dice;
using PFGame.Health;
using PFGame.Status;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PFGame.Data
{
    [Flags]
    public enum EffectApplicationFlags
    {
        None = 0,
        UseOverridePosition = 1 << 0,
        IsBasicDamage = 1 << 1,
    }

    // A struct that gives us more info from systems that apply effects
    // For example - a projectile that spawns a projectile needs to give us the position to do that from
    public struct EffectApplicationContext
    {
        public Vector3 OverridePos;
        public EffectApplicationFlags Flags;
    }

    public struct EffectContext
    {
        public PFActionContext ActionContext;
        public EffectApplicationContext ApplicationContext;
        public PFCheck Check;
        public PFCharacter Source;
        public PFTarget Target;
        public EffectTargetIdentifier TargetIdentifier;
        public int DamageDealt;
        public CheckResult TargetResult;
        public Dictionary<int, CheckResult> AllResults;
        public Guid ActionGuid;
    }

    public abstract class PFEffect
    {
        public ContextualCharacterEnum CharacterEnum;

        public abstract void ApplyEffect(ref EffectContext context);

        protected PFCharacter GetEffectCharacter(ref EffectContext context)
        {
            return CharacterEnum == ContextualCharacterEnum.Source ? context.Source : context.Target.CharacterTarget;
        }

        public abstract bool TriggersResultFeedback();
    }

    // Goes through a list of effects, and performs the first valid one
    public class PFEffectSelector : PFEffect
    {
        public List<ConditionalEffect> SelectorEffects;

        public override void ApplyEffect(ref EffectContext context)
        {
            foreach (var effect in SelectorEffects)
            {
                ConditionContext conditionContext = new ConditionContext
                {
                    Source = context.Source,
                    Target = context.Target
                };

                if(effect.Condition.Evaluate(conditionContext))
                {
                    // Apply the first valid effect then quit
                    effect.Effect.ApplyEffect(ref context);
                    return;
                }
            }
        }

        public override bool TriggersResultFeedback()
        {
            return false;
        }
    }

    public abstract class PFDamageEffect : PFEffect
    {
        public struct DamageContext
        {
            public DamageType DamageType;
            public int DamageAmount;
            public DamageFlags DamageFlags;
        }
        
        public DamageFlags DamageFlags;

        protected void DealDamage(ref EffectContext context, int diceResult, DamageType damageType)
        {
            PFCharacter effectCharacter = GetEffectCharacter(ref context);
            if (!effectCharacter)
                return;

            bool doubleDamage = DamageFlags.HasFlag(DamageFlags.DealDouble);
            bool halfDamage = DamageFlags.HasFlag(DamageFlags.DealHalf);

            if (context.ApplicationContext.Flags.HasFlag(EffectApplicationFlags.IsBasicDamage))
            {
                if (context.TargetResult == CheckResult.Success)
                {
                    halfDamage = true;
                }
                else if (context.TargetResult == CheckResult.CriticalFailure)
                {
                    doubleDamage = true;
                }
            }

            if (doubleDamage)
                diceResult = diceResult * 2;

            if (halfDamage)
                diceResult = Mathf.Max(Mathf.FloorToInt((float)diceResult / 2.0f), 1);
            
            if (effectCharacter)
            {
                context.DamageDealt += diceResult;
                
                DamageContext damageContext = new DamageContext
                {   DamageType = damageType, 
                    DamageAmount = context.DamageDealt, 
                    DamageFlags = DamageFlags };
                effectCharacter.HealthComponent.DealDamage(damageContext);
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

        public override bool TriggersResultFeedback()
        {
            return true;
        }
    }

    public class PFEffectDealBasicDamage : PFDamageEffect
    {
        public override void ApplyEffect(ref EffectContext context)
        {
            if (context.ActionContext.BasicDamageResults == null)
                return;

            if (context.TargetResult == CheckResult.CriticalSuccess)
                return;

            foreach (DamageResult damageResult in context.ActionContext.BasicDamageResults)
            {
                context.ApplicationContext.Flags = context.ApplicationContext.Flags | EffectApplicationFlags.IsBasicDamage;

                DealDamage(ref context, damageResult.DamageAmount, damageResult.DamageType);

                context.ApplicationContext.Flags = context.ApplicationContext.Flags & ~EffectApplicationFlags.IsBasicDamage;
            }
        }
    }

    public class PFEffectDealDamage : PFDamageEffect
    {
        public DamageRoll DamageRoll;

        public override void ApplyEffect(ref EffectContext context)
        {
            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            int diceResult = diceManager.RollDice(DamageRoll.DiceRoll, out int diceNumber);

            DealDamage(ref context, diceResult, DamageRoll.DamageType);
        }
    }
    

    public class PFEffectSpawnProjectile : PFEffect
    {
        public AssetReferenceGameObject ProjectileRef;
        public EffectBlock ProjectileEffects;
        public ProjectileFlags ProjectileFlags;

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
                    projectile.InitProjectile(ProjectileEffects, context, context.Source, context.Target, ProjectileFlags);
                }
                else
                {
                    GameLogger.LogWarning(string.Format("PFEffectSpawnProjectile::ApplyEffect - Spawned object {0} has no projectile component", projectileObject.name));
                    applyEffectsImmediately = true;
                }
            }
            else
            {
                applyEffectsImmediately = true;
            }

            asyncProjectileLoad.Release();

            List<ConditionalEffect> effectsToApply = CheckHelpers.GetEffectsToApplyFromResult(ProjectileEffects, context.TargetResult);
            if (applyEffectsImmediately && effectsToApply != null)
            {
                ConditionContext conditionContext = new ConditionContext(context);

                // Failsafe - Apply projectile effects if we can't load the projectile
                foreach (var conditionalEffect in effectsToApply)
                {
                    if(conditionalEffect.Condition != null || conditionalEffect.Condition.Evaluate(conditionContext))
                    {
                        conditionalEffect.Effect.ApplyEffect(ref context);
                    }
                }
            }
        }

        public override bool TriggersResultFeedback()
        {
            return false;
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

        public override bool TriggersResultFeedback()
        {
            return true;
        }
    }

    public class PFEffectRemoveStatus : PFEffect
    {
        public GuidObjectRef<StatusSO> StatusGuid;

        public override void ApplyEffect(ref EffectContext context)
        {
            if (StatusGuid.GetGuid() == Guid.Empty)
                return;

            PFCharacter character = GetEffectCharacter(ref context);
            if (!character || !character.TryGetComponent<PFStatusComponent>(out PFStatusComponent targetStatusComp))
                return;

            targetStatusComp.RemoveStatus(StatusGuid.GetGuid());
        }

        public override bool TriggersResultFeedback()
        {
            return true;
        }
    }
    
    public class PFEffectHeal : PFEffect
    {
        public DiceRoll DiceRoll;

        public override void ApplyEffect(ref EffectContext context)
        {

            PFCharacter character = GetEffectCharacter(ref context);
            if (!character || !character.TryGetComponent<HealthComponent>(out HealthComponent targetHealthComp))
                return;

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            int healAmount = diceManager.RollDice(DiceRoll, out int diceNumber);
            targetHealthComp.Heal((short)healAmount);
        }

        public override bool TriggersResultFeedback()
        {
            return true;
        }
    }
}
