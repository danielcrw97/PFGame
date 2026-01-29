using HighlightPlus;
using PFGame.Character;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Dice;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor.Timeline.Actions;

namespace PFGame.Combat
{
    public static class CheckHelpers
    {
        public static sbyte CalculateCheckModifier(PFCharacter targetCharacter, in PFCheck check, in PFActionContext context, in ActionData actionData, in CheckParams checkParams)
        {
            // TODO have all targets make check for say AOE spell
            PFCharacter checkCharacter = check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.Source : targetCharacter;
            if (!checkCharacter)
            {
                GameLogger.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null source");
                return 0;
            }

            PFAttribute forcedAttribute = CalculateForcedAttribute(checkCharacter, in checkParams);
            sbyte profBonus = checkParams.ForceProfModifier ? checkParams.ForcedProfModifier : checkCharacter.CalculateProficiencyBonus(check.CheckProficiency, forcedAttribute);

            return CalculateResultWithModifiers(in check, profBonus, checkCharacter, in actionData, false, in checkParams, in context);
        }

        public static sbyte CalculateCheckDC(PFCharacter targetCharacter, in PFCheck check, in PFActionContext context, in ActionData actionData, in CheckParams checkParams)
        {
            PFCharacter dcCharacter = check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? targetCharacter : context.Source;
            if (!dcCharacter)
            {
                GameLogger.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null target");
                return 0;
            }

            sbyte checkDC = dcCharacter.CalculateProficiencyDC(check.DCProficiency);

            return CalculateResultWithModifiers(in check, checkDC, dcCharacter, in actionData, true, in checkParams, in context);
        }

        public static sbyte CalculateResultWithModifiers(in PFCheck check, sbyte checkValue, PFCharacter checkCharacter, in ActionData actionData, bool isDC, in CheckParams checkParams, in PFActionContext context)
        {
            ModifierValidityFlags validityFlags = isDC ? ModifierValidityFlags.DC : ModifierValidityFlags.Check;
            PFModifier.AddValidityFlagsFromProficiency(isDC ? check.DCProficiency : check.CheckProficiency, ref validityFlags);

            // Add validity flags from action - e.g. for attacks
            // Do not do this for the DC as this leads to cases like the AC changing for MAP
            if(!isDC)
            {
                PFModifier.AddValidityFlagsFromActionTraits(actionData.Traits, ref validityFlags);
            }

            // Add modifiers that are valid from statuses, MAP etc
            ModifierBlock checkModifierBlock = new ModifierBlock();

            // Statuses
            checkCharacter.PassiveComponent.AddPassiveModifiers(ref checkModifierBlock, validityFlags, checkParams.IsPreview);

            // Off-Guard/Flanking
            bool isMeleeAttack = actionData.Traits.HasFlag(ActionTraits.Strike) && checkParams.WeaponType == Weapon.WeaponType.Melee;
            if(isDC && validityFlags.HasFlag(ModifierValidityFlags.AC) && CombatHelpers.IsTargetOffGuardToSource(context.Source, checkCharacter, isMeleeAttack))
            {
                CombatHelpers.AddOffGuardModifiers(ref checkModifierBlock, validityFlags);
            }

            // MAP
            if(actionData.Traits.HasFlag(ActionTraits.Attack) && !isDC)
            {
                PFModifier mapModifier = CombatHelpers.GetModifierForMAP(checkCharacter.CombatComponent.GetMapLevel(), checkParams.WeaponTraits.HasFlag(WeaponTraits.Agile));
                if (mapModifier.ModifierAmount != 0)
                {
                    checkModifierBlock.TryAddModifierToBlock(mapModifier, null, validityFlags);
                }
            }

            // Apply inventory item modifiers!

            sbyte finalBonus = checkModifierBlock.GetResultFromModifiers(checkValue);
            return finalBonus;
        }

        public static List<ConditionalEffect> GetEffectsToApplyFromResult(EffectBlock effects, CheckResult checkResult)
        {
            switch (checkResult)
            {
                case CheckResult.CriticalSuccess:
                    return effects.CritSuccessEffects.IsNullOrEmpty() ? effects.SuccessEffects : effects.CritSuccessEffects;
                case CheckResult.Success:
                    return effects.SuccessEffects;
                case CheckResult.Failure:
                    return effects.FailureEffects;
                case CheckResult.CriticalFailure:
                    return effects.CritFailureEffects.IsNullOrEmpty() ? effects.FailureEffects : effects.CritFailureEffects;
                default:
                    return null;
            }
        }

        static PFAttribute CalculateForcedAttribute(PFCharacter character, in CheckParams checkParams)
        {
            if(checkParams.WeaponTraits.HasFlag(WeaponTraits.Finesse) && character.IsHero())
            {
                PFHero hero = (PFHero)character;
                return (hero.GetAttributeModifier(PFAttribute.Dexterity) >= hero.GetAttributeModifier(PFAttribute.Strength)) ? PFAttribute.Dexterity : PFAttribute.Strength;
            }

            return PFAttribute.INVALID;
        }
    }
}
