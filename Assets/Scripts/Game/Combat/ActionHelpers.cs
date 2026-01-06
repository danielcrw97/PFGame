using Library.Math;
using PFGame.Character;
using PFGame.Data;
using PFGame.Navigation;
using PFGame.Spell;
using System;

namespace PFGame.Combat
{
    public enum ActionHelperFlags
    {
        None = 0,
        IgnoreRange = 1 << 0,
    }

    public static class ActionHelpers
    {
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

            return true;
        }

        public static int GetRangeForAction(PFCharacter character, in ActionData actionData)
        {
            PFExpressionContext expressionContext = new PFExpressionContext();
            expressionContext.Character = character;

            return actionData.RangeExpression != null ? actionData.RangeExpression.Evaluate(expressionContext) : actionData.RangeConstant;
        }

        public static bool IsCharacterValidActionTarget(PFCharacter source, PFCharacter target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags)
        {
            // Check if the target is immune to the action
            if (target.StatusComponent && target.StatusComponent.IsImmuneToActionFromSource(characterAction.ActionGuid, source))
            {
                return false;
            }

            return IsTargetValidActionTarget(source, new PFTarget(target), characterAction, in actionData, flags);
        }

        public static bool IsTargetValidActionTarget(PFCharacter source, PFTarget target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags)
        {
            if(characterAction.SpellbookSource != null)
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

            int actionRange = ActionHelpers.GetRangeForAction(source, in actionData);
            float maxRealDist = NavigationHelpers.ConvertPFDistanceToRangeDistance(actionRange);
            if (!flags.HasFlag(ActionHelperFlags.IgnoreRange) && (target.GetPosition().GetXZDist(source.transform.position) >= maxRealDist))
            {
                return false;
            }

            EffectContext conditionContext = new EffectContext
            {
                Source = source,
                Target = target,
            };

            if (actionData.TargetCondition != null && !actionData.TargetCondition.Evaluate(conditionContext))
                return false;

            return true;
        }

        public static bool IsTargetValidForNPCDecisionAction(PFCharacter source, PFCharacter target, CharacterAction characterAction, in ActionData actionData, ActionHelperFlags flags)
        {
            RelationshipComponent relationshipComp = source.RelationshipComponent;
            Relationship targetRelationship = relationshipComp.GetRelationshipToCharacter(target);
            if (actionData.Traits.HasFlag(ActionTraits.Hostile) && targetRelationship != Relationship.Enemy)
                return false;

            return IsCharacterValidActionTarget(source, target, characterAction, in actionData, flags);
        }
    }
}
