using Library.Math;
using PFGame.Character;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Equipment;
using PFGame.Navigation;
using PFGame.Weapon;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Combat
{
    public enum ActionHelperFlags
    {
        None = 0,
        IgnoreRange = 1 << 0,
        IgnoreLoS = 1 << 1,
    }

    public enum InvalidTargetReason
    {
        None,
        NoSpellslots,
        TemporarilyImmune,
        OutOfRange,
        IsSelf,
        IsEnemy,
        LineOfSight,
        NoPath,
        NotEnoughActions,
        HasStatus
    }

    public struct InvalidActionOutput
    {
        public InvalidTargetReason Reason;
        public bool Inverse;
    }

    public static class ActionHelpers
    {
        public static float EstimateActionSuccessChance(in ActionData actionData, PFCharacter source, PFCharacter target)
        {
            PFActionContext context = new PFActionContext
            {
                Source = source,
                MainTarget = new PFTarget(target)
            };

            sbyte checkModifier = 0;
            sbyte dcModifier = 0;
            bool flipChance = false;

            CheckParams checkParams = new CheckParams();
            checkParams.IsPreview = true;

            if (ActionHasWeaponAttack(actionData, out PFBehaviourPerformWeaponAttack weaponBehaviour))
            {
                PFProficiency weaponProficiency = PFProficiency.MartialWeapons;
                if (source.IsHero())
                {
                    if (source.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
                    {
                        Guid mainWeapon = equipmentComp.GetEquippedWeaponGuid();
                        ref readonly WeaponData weaponData = ref GuidManagerMap.WeaponManager.TryGetGuidObject(mainWeapon, out bool success);

                        if(success)
                        {
                            weaponProficiency = WeaponHelpers.GetProficiencyForWeapon(weaponData);
                            checkParams.WeaponTraits = weaponData.WeaponTraits;
                            checkParams.WeaponType = weaponData.WeaponType;
                        }
                        else
                        {
                            GameLogger.LogWarning(string.Format("Could not find weapon data for weapon attack task for action {0}!", actionData.Name != null ? actionData.Name.GetLocalizedString() : ""));
                            return 0.0f;
                        }
                    }
                    else
                    {
                        GameLogger.LogWarning(string.Format("Could not find equipment component for weapon attack task for action {0}!", actionData.Name != null ? actionData.Name.GetLocalizedString() : ""));
                        return 0.0f;
                    }
                }
                else
                {
                    checkParams.WeaponTraits = actionData.WeaponTraits;
                    checkParams.ForceProfModifier = weaponBehaviour.IsNPCAttack;
                    checkParams.ForcedProfModifier = weaponBehaviour.BaseAttackBonus;
                }

                PFCheck weaponCheck = new PFCheck
                {
                    CheckProficiency = weaponProficiency,
                    DCProficiency = PFProficiency.AC,
                    CharacterToPerformCheck = ContextualCharacterEnum.Source
                };

                checkModifier = CheckHelpers.CalculateCheckModifier(target, in weaponCheck, in context, in actionData, in checkParams);
                dcModifier = CheckHelpers.CalculateCheckDC(target, in weaponCheck, in context, in actionData, in checkParams);
            }
            else
            {
                PFCheck actionCheck = GetActionCheck(in actionData);

                if (actionCheck.CheckProficiency == PFProficiency.None)
                    return 1.0f;

                checkModifier = CheckHelpers.CalculateCheckModifier(target, in actionCheck, in context, in actionData, in checkParams);
                dcModifier = CheckHelpers.CalculateCheckDC(target, in actionCheck, in context, in actionData, in checkParams);

                flipChance = actionCheck.CharacterToPerformCheck == ContextualCharacterEnum.Target;
            }

            float checkSuccessChance = Mathf.Clamp(21 - (dcModifier - checkModifier), 1, 19) / 20.0f;
            return flipChance ? 1.0f - checkSuccessChance : checkSuccessChance;
        }

        public static bool ActionHasWeaponAttack(in ActionData actionData, out PFBehaviourPerformWeaponAttack weaponAttackBehaviour)
        {
            weaponAttackBehaviour = null;

            if (actionData.Behaviours == null)
                return false;

            foreach(var behaviour in actionData.Behaviours)
            {
                if (behaviour.GetBehaviourType() == PFBehaviourType.WeaponAttack)
                {
                    weaponAttackBehaviour = (PFBehaviourPerformWeaponAttack)behaviour;
                    return true;
                }
            }

            return false;
        }

        public static PFCheck GetActionCheck(in ActionData actionData)
        {
            if (actionData.Behaviours == null)
                return default;

            foreach(PFBehaviour behaviour in actionData.Behaviours)
            {
                if(behaviour.GetBehaviourType() == PFBehaviourType.PerformAbility)
                {
                    PFBehaviourAbilityTask abilityBehaviour = (PFBehaviourAbilityTask)behaviour;
                    return abilityBehaviour.Check;
                }
            }

            return default;
        }

        public static bool CanCharacterUseAction(PFCharacter source, CharacterAction characterAction, in ActionData actionData)
        {
            if (!source.CombatComponent)
                return false;

            byte baseActionCost = actionData.ActionCost;
            if (baseActionCost > source.CombatComponent.GetRemainingActions())
                return false;

            if (characterAction.SpellbookSource != null)
            {
                ref readonly SpellData spellData = ref GuidManagerMap.SpellManager.TryGetGuidObject(characterAction.SpellGuid, out bool success);

                if (success) 
                {
                    Spell.KnownSpell knownSpell = new Spell.KnownSpell
                    {
                        SpellGuid = new GuidObjectRef<SpellSO>(characterAction.SpellGuid),
                        Level = spellData.BaseLevel
                    };

                    if (!characterAction.SpellbookSource.CanCastSpell(knownSpell))
                        return false;
                }
            }

            if(source.StatusComponent.IsProne() && !actionData.ActionFlags.HasFlag(ActionFlags.AllowWhileProne))
            {
                return false;
            }

            // If this action is a self action, the self must be a valid target
            if(actionData.SelectionType == SelectionType.Self && !IsCharacterValidActionTarget(source, source, characterAction, in actionData, ActionHelperFlags.IgnoreRange | ActionHelperFlags.IgnoreLoS, out InvalidActionOutput invalidOutput))
            {
                return false;
            }

            return true;
        }

        public static int GetRangeForAction(PFCharacter character, in ActionData actionData)
        {
            PFExpressionContext expressionContext = new PFExpressionContext();
            expressionContext.Character = character;

            return actionData.RangeExpression != null ? actionData.RangeExpression.Evaluate(expressionContext) : actionData.RangeConstant;
        }

        public static bool IsCharacterValidActionTarget(PFCharacter source, PFCharacter target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags, out InvalidActionOutput invalidTargetOutput)
        {
            invalidTargetOutput = new InvalidActionOutput();

            // Check if the target is immune to the action
            if (target.StatusComponent && target.StatusComponent.IsImmuneToActionFromSource(characterAction.ActionGuid, source))
            {
                invalidTargetOutput.Reason = InvalidTargetReason.TemporarilyImmune;
                return false;
            }

            return IsTargetValidActionTarget(source, new PFTarget(target), characterAction, in actionData, flags, out invalidTargetOutput);
        }

        public static bool IsTargetValidActionTarget(PFCharacter source, PFTarget target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags, out InvalidActionOutput invalidTargetOutput)
        {
            invalidTargetOutput = new InvalidActionOutput();

            // Check we can target ourself
            if(source == target.CharacterTarget && !CanTargetSelf(source, characterAction, in actionData, flags))
            {
                invalidTargetOutput.Reason = InvalidTargetReason.IsSelf;
                invalidTargetOutput.Inverse = true;
                return false;
            }

            int actionRange = ActionHelpers.GetRangeForAction(source, in actionData);
            float maxRealDist = NavigationHelpers.ConvertPFDistanceToRangeDistance(actionRange);
            if (!flags.HasFlag(ActionHelperFlags.IgnoreRange) && (target.GetPosition().GetXZDist(source.transform.position) >= maxRealDist))
            {
                invalidTargetOutput.Reason = InvalidTargetReason.OutOfRange;
                return false;
            }

            // TODO dcrowe - Probably will need more complicated logic later
            if(!flags.HasFlag(ActionHelperFlags.IgnoreLoS) && AstarPath.active.Linecast(source.GetPosHalfwayUpCharacter(), target.GetPosition()))
            {
                invalidTargetOutput.Reason = InvalidTargetReason.LineOfSight;
                return false;
            }

            ConditionContext conditionContext = new ConditionContext
            {
                Source = source,
                Target = target,
            };

            ConditionOutput conditionOutput = new ConditionOutput();
            if (actionData.TargetCondition != null && !actionData.TargetCondition.Evaluate(conditionContext, ref conditionOutput))
            {
                invalidTargetOutput.Reason = conditionOutput.InvalidReason;
                invalidTargetOutput.Inverse = conditionOutput.Inverse;
                return false;
            }

            return true;
        }

        public static void ApplyEffectsWithContext(List<ConditionalEffect> effectList, in ConditionContext conditionContext, ref EffectContext effectContext)
        {
            if(effectList != null)
            {
                foreach (ConditionalEffect effect in effectList)
                {
                    if (effect.Condition == null || effect.Condition.Evaluate(conditionContext))
                    {
                        effect.Effect.ApplyEffect(ref effectContext);
                    }
                }
            }

            if(effectList.IsNullOrEmpty())
            {
                ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(effectContext.ActionGuid);

                /*
                if ((ProficiencyHelpers.IsSavingThrow(_check.CheckProficiency) || ProficiencyHelpers.IsSkillCheck(_check.CheckProficiency)) && context.MainTarget.CharacterTarget)
                {
                    GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                    globalPopups.InfoText.Spawn(effectContext.Target.CharacterTarget.GetPosAtTopOfCharacter(), "Saved", context.MainTarget.CharacterTarget.transform);
                }
                */
            }
        }

        public static bool IsCharacterValidTargetForNPCDecisionAction(PFCharacter source, PFCharacter target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags)
        {
            RelationshipComponent relationshipComp = source.RelationshipComponent;
            Relationship targetRelationship = relationshipComp.GetRelationshipToCharacter(target);
            if (actionData.Traits.HasFlag(ActionTraits.Hostile) && targetRelationship != Relationship.Enemy)
                return false;

            return IsCharacterValidActionTarget(source, target, characterAction, in actionData, flags, out InvalidActionOutput invalidTargetOutput);
        }

        // TODO dcrowe - Make these localized strings in data
        public static string GetInvalidTargetReasonString(InvalidTargetReason invalidReason, bool inverse)
        {
            switch (invalidReason)
            {
                case InvalidTargetReason.None:
                    return "";

                case InvalidTargetReason.NoSpellslots:
                    return "Missing spell slot";

                case InvalidTargetReason.TemporarilyImmune:
                    return "Target currently immune";

                case InvalidTargetReason.OutOfRange:
                    return inverse ? "Target too close" : "Out of range";

                case InvalidTargetReason.IsSelf:
                    return inverse ? "Is self" : "Is not self";

                case InvalidTargetReason.IsEnemy:
                    return inverse ? "Is enemy" : "Is not enemy";

                case InvalidTargetReason.LineOfSight:
                    return "No line of sight";

                case InvalidTargetReason.NoPath:
                    return "No path";

                case InvalidTargetReason.NotEnoughActions:
                    return "Not enough actions";

                case InvalidTargetReason.HasStatus:
                    return inverse ? "Has status" : "Does not have status";

                default:
                    GameLogger.LogWarning(string.Format("Could not get invalid target reason string for reason {0}", invalidReason.ToString()));
                    return "";
            }
        }

        static bool CanTargetSelf(PFCharacter source, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags)
        {
            if (actionData.Traits.HasFlag(ActionTraits.Hostile))
            {
                return false;
            }

            return true;
        }
    }
}
