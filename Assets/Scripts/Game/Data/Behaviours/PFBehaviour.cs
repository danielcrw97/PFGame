using JetBrains.Annotations;
using Library;
using Pathfinding;
using PFGame.AI;
using PFGame.Character;
using PFGame.Health;
using PFGame.VFX;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Data
{
    public enum PFBehaviourType
    {
        MoveToTarget,
        WeaponAttack,
        PerformAbility
    }

    // Data driven behaviour for a PFCharacter
    public abstract class PFBehaviour
    {
        public abstract BaseTask CreateTaskFromBehaviour(in PFActionContext context, Guid actionGuid);

        public abstract PFBehaviourType GetBehaviourType();
    }

    public class PFBehaviourMoveToTarget : PFBehaviour
    {
        public int MoveRange;

        public override BaseTask CreateTaskFromBehaviour(in PFActionContext context, Guid actionGuid)
        {
            PFTarget mainTarget = context.MainTarget;

            // Already have a path, move down it
            if(context.CalculatedPath != null)
            {
                return new MoveDownPathTask(context.Source, context.CalculatedPath);
            }

            if (MoveRange == 0)
            {
                Vector3 targetPos = mainTarget.GetPosition();
                return new MoveToPositionTask(context.Source, targetPos);
            }

            if(context.Source.TryGetComponent<NavigationComponent>(out NavigationComponent navComp))
            {
                ABPath pathInRange = navComp.CalculatePathWithinRangeAndLoS(mainTarget.GetPosition(), MoveRange);
                if(pathInRange != null)
                {
                    return new MoveDownPathTask(context.Source, pathInRange);
                }
            }

            return null;
        }

        public override PFBehaviourType GetBehaviourType()
        {
            return PFBehaviourType.MoveToTarget;
        }
    }

    public class PFBehaviourPerformWeaponAttack : PFBehaviour
    {
        public bool IsNPCAttack;

        [ShowIf("IsNPCAttack")]
        public sbyte BaseAttackBonus;
        [ShowIf("IsNPCAttack")]
        public List<DamageRoll> BaseAttackDamages;

        public override BaseTask CreateTaskFromBehaviour(in PFActionContext context, Guid actionGuid)
        {
            if(context.MainTarget.CharacterTarget)
            {
                WeaponAttackParams attackParams = new WeaponAttackParams
                {
                    ActionGuid = actionGuid,
                    Target = context.MainTarget.CharacterTarget,
                    AttackBonus = BaseAttackBonus,
                    AttackDamageRolls = BaseAttackDamages,
                    IsRHAttack = true
                };

                return new WeaponAttackTask(context.Source, in context, attackParams);
            }

            return null;
        }

        public override PFBehaviourType GetBehaviourType()
        {
            return PFBehaviourType.WeaponAttack;
        }
    }

    public class PFBehaviourAbilityTask : PFBehaviour
    {
        public PFCheck Check;
        public DamageRoll[] BasicDamage;
        public EffectBlock Effects;
        public AssetReferenceT<AnimationClip> AnimClip;
        public AbilityAnimationType AnimationType;
        public VFXSpawnInfo AbilityVFX;
        public AbilityFlags AbilityFlags;

        public override BaseTask CreateTaskFromBehaviour(in PFActionContext context, Guid actionGuid)
        {
            AbilityParams abilityParams = new AbilityParams
            {
                ActionGuid = actionGuid,
                AbilityCheck = Check,
                EffectBlock = Effects,
                AbilityAnimType = AnimationType,
                AbilityAnim = AnimClip,
                AbilityVFX = AbilityVFX,
                BasicDamage = BasicDamage,
                Flags = AbilityFlags,
            };

            return new AbilityTask(context.Source, abilityParams, context);
        }

        public override PFBehaviourType GetBehaviourType()
        {
            return PFBehaviourType.PerformAbility;
        }
    }
}
