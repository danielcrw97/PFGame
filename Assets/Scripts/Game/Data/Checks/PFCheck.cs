using Data;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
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

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_actionGuid);

            sbyte finalBonus = CalculateCheckModifier(in context, actionData);
            sbyte finalDC = CalculateCheckDC(in context, actionData);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            _result = diceManager.RollCheck(finalBonus, finalDC);
        }

        public void ApplyEffects(in PFActionContext context)
        {
            // Perform common effects
            if(_check.Effects.CommonEffects != null)
            {
                PerformListOfEffects(in context, _check.Effects.CommonEffects);
            }

            // Perform effects for result
            List<ConditionalEffect> resultEffects = GetEffectsToApplyFromResult(_result);
            if(resultEffects != null)
            {
                PerformListOfEffects(in context, resultEffects);
            }

            // NOTE: We ignore common effects here as they often count things like applying immunities
            // In those cases we still want to make sure to show the 'Saved' text
            if (resultEffects == null || resultEffects.Count == 0)
            {
                HandleNoEffects(in context);
            }
        }

        void PerformListOfEffects(in PFActionContext context, List<ConditionalEffect> effectList)
        {
            foreach (ConditionalEffect effect in effectList)
            {
                EffectContext checkContext = new EffectContext
                {
                    Source = context.Source,
                    Target = context.MainTarget
                };

                if (effect.Condition == null || effect.Condition.Evaluate(checkContext))
                {
                    effect.Effect.ApplyEffect(ref checkContext);
                }
            }
        }

        sbyte CalculateCheckModifier(in PFActionContext context, in ActionData actionData)
        {
            // TODO have all targets make check for say AOE spell
            PFCharacter checkCharacter = _check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.Source : context.MainTarget.CharacterTarget;
            if (!checkCharacter)
            {
                GameLogger.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null source");
                return 0;
            }

            sbyte profBonus = _params.ForceProfModifier ? _params.ForcedProfModifier : checkCharacter.CalculateProficiencyBonus(_check.CheckProficiency, PFAttribute.INVALID);

            return CalculateResultWithModifiers(profBonus, checkCharacter, in actionData, false);
        }

        sbyte CalculateCheckDC(in PFActionContext context, in ActionData actionData)
        {
            PFCharacter dcCharacter = _check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.MainTarget.CharacterTarget : context.Source;
            if (!dcCharacter)
            {
                GameLogger.LogWarning("PFCheckMaker::CalculateCheckModifier - Attempting check with null target");
                return 0;
            }

            sbyte checkDC = dcCharacter.CalculateProficiencyDC(_check.DCProficiency);

            return CalculateResultWithModifiers(checkDC, dcCharacter, in actionData, true);
        }

        sbyte CalculateResultWithModifiers(sbyte checkValue, PFCharacter checkCharacter, in ActionData actionData, bool isDC)
        {
            ModifierValidityFlags validityFlags = isDC ? ModifierValidityFlags.DC : ModifierValidityFlags.Check;
            PFModifier.AddValidityFlagsFromProficiency(isDC ? _check.DCProficiency : _check.CheckProficiency, ref validityFlags);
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

        void HandleNoEffects(in PFActionContext context)
        {
            if(ProficiencyHelpers.IsSavingThrow(_check.CheckProficiency) && context.MainTarget.CharacterTarget)
            {
                GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                globalPopups.InfoText.Spawn(context.MainTarget.CharacterTarget.GetPosAtTopOfCharacter(), "Saved", context.MainTarget.CharacterTarget.transform);
            }
        }
    }

    public struct EffectBlock
    {
        public List<ConditionalEffect> CritSuccessEffects;
        public List<ConditionalEffect> SuccessEffects;
        public List<ConditionalEffect> FailureEffects;
        public List<ConditionalEffect> CritFailureEffects;

        public List<ConditionalEffect> CommonEffects;
    }
}
