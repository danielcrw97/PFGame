using PFGame.Character;
using PFGame.Combat;
using PFGame.Dice;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEditor.Timeline.Actions;
using UnityEngine;

namespace PFGame.Data
{
    public enum CheckFlags
    {
        CritSuccessUsesSucessEffects = 1 << 0,
        CritFailUsesFailEffects = 1 << 1,
    }

    public enum CheckOutcome
    {
        CriticalSuccess,
        Success,
        Failure,
        CriticalFailure
    }

    public struct PFCheck
    {
        public PFProficiency CheckProficiency;
        public PFProficiency DCProficiency;
        public ContextualCharacterEnum CharacterToPerformCheck;
        public EffectBlock Effects;
    }

    public struct EffectContext
    {
        public PFCharacter Source;
        public PFTarget Target;
        public int DamageDealt;
    }

    public struct CheckParams
    {
        public WeaponTraits WeaponTraits;
        public sbyte ForcedProfModifier;
        public bool ForceProfModifier;
    }

    public struct PFCheckMaker
    {
        PFCheck _check;
        CheckParams _params;
        CheckResult _result;
        Guid _actionGuid;

        public CheckResult Result => _result;

        // TODO dcrowe - Map of targets to results!

        public PFCheckMaker(in PFCheck checkToMake, CheckParams checkParams, Guid actionGuid)
        {
            _check = checkToMake;
            _params = checkParams;
            _result = CheckResult.Failure;
            _actionGuid = actionGuid;
        }

        public void MakeCheck(in PFActionContext context)
        {
            // Auto succeed effects that require no roll!
            if(_check.CheckProficiency == PFProficiency.None)
            {
                _result = CheckResult.Success;
                return;
            }

            GuidManagerMap.ActionManager.TryGetGuidObject(_actionGuid, out ActionData actionData);

            sbyte finalBonus = CalculateCheckModifier(in context, actionData);
            sbyte finalDC = CalculateCheckDC(in context, actionData);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            _result = diceManager.RollCheck(finalBonus, finalDC);
        }

        public void ApplyEffects(in PFActionContext context)
        {
            List<ConditionalEffect> effectsToApply = GetEffectsToApplyFromResult(_result);

            if(effectsToApply != null)
            {
                foreach(ConditionalEffect effect in effectsToApply)
                {
                    EffectContext checkContext = new EffectContext
                    {
                        Source = context.Source,
                        Target = context.MainTarget
                    };

                    if(effect.Condition == null || effect.Condition.Evaluate(checkContext))
                    {
                        effect.Effect.ApplyEffect(ref checkContext);
                    }
                }
            }
        }

        sbyte CalculateCheckModifier(in PFActionContext context, in ActionData actionData)
        {
            // TODO have all targets make check for say AOE spell
            PFCharacter checkCharacter = _check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.Source : context.MainTarget.CharacterTarget;
            if (!checkCharacter)
            {
                Debug.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null source");
                return 0;
            }

            sbyte profBonus = _params.ForceProfModifier ? _params.ForcedProfModifier : checkCharacter.CalculateProficiencyBonus(_check.CheckProficiency, PFAttribute.INVALID);

            return CalculateResultWithModifiers(profBonus, checkCharacter, in actionData);
        }

        sbyte CalculateCheckDC(in PFActionContext context, in ActionData actionData)
        {
            PFCharacter dcCharacter = _check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.MainTarget.CharacterTarget : context.Source;
            if (!dcCharacter)
            {
                Debug.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null target");
                return 0;
            }

            sbyte checkDC = dcCharacter.CalculateProficiencyDC(_check.DCProficiency);

            return CalculateResultWithModifiers(checkDC, dcCharacter, in actionData);
        }

        sbyte CalculateResultWithModifiers(sbyte checkValue, PFCharacter checkCharacter, in ActionData actionData)
        {
            ModifierValidityFlags validityFlags = ModifierValidityFlags.None;
            PFModifier.AddValidityFlagsFromProficiency(_check.CheckProficiency, ref validityFlags);
            PFModifier.AddValidityFlagsFromActionTraits(actionData.Traits, ref validityFlags);

            // Add modifiers that are valid from statuses, MAP etc
            ModifierBlock checkModifierBlock = new ModifierBlock();

            // Statuses
            checkCharacter.StatusComponent.AddStatusModifiers(ref checkModifierBlock, validityFlags);

            // MAP
            PFModifier mapModifier = CombatHelpers.GetModifierForMAP(checkCharacter.CombatComponent.GetMapLevel(), _params.WeaponTraits.HasFlag(WeaponTraits.Agile));
            if(mapModifier.ModifierAmount != 0)
            {
                checkModifierBlock.TryAddModifierToBlock(mapModifier, null, validityFlags);
            }
            checkModifierBlock.TryAddModifierToBlock(CombatHelpers.GetModifierForMAP(checkCharacter.CombatComponent.GetMapLevel(), _params.WeaponTraits.HasFlag(WeaponTraits.Agile)), null, validityFlags);

            // Apply inventory item modifiers!

            sbyte finalBonus = checkModifierBlock.GetResultFromModifiers(checkValue);
            return finalBonus;
        }

        List<ConditionalEffect> GetEffectsToApplyFromResult(CheckResult checkResult)
        {
            switch(checkResult)
            {
                case CheckResult.CriticalSuccess:
                    return _check.Effects.CritSuccessEffects.IsNullOrEmpty() ? _check.Effects.SuccessEffects : _check.Effects.CritSuccessEffects;
                case CheckResult.Success:
                    return _check.Effects.SuccessEffects;
                case CheckResult.Failure:
                    return _check.Effects.FailureEffects;
                case CheckResult.CriticalFailure:
                    return _check.Effects.CritFailureEffects.IsNullOrEmpty() ? _check.Effects.FailureEffects : _check.Effects.CritFailureEffects;
                default:
                    return null;
            }
        }
    }

    public struct EffectBlock
    {
        public List<ConditionalEffect> CritSuccessEffects;
        public List<ConditionalEffect> SuccessEffects;
        public List<ConditionalEffect> FailureEffects;
        public List<ConditionalEffect> CritFailureEffects;
    }
}
