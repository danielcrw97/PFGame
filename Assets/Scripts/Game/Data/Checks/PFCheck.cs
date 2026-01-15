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
        EffectBlock _effectBlock;
        CheckParams _params;
        CheckResult _result;
        Guid _actionGuid;

        public CheckResult Result => _result;

        // TODO dcrowe - Map of targets to results!

        public PFCheckMaker(in PFCheck checkToMake, in EffectBlock effectBlock, CheckParams checkParams, Guid actionGuid)
        {
            _check = checkToMake;
            _effectBlock = effectBlock;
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

            sbyte finalBonus = CheckHelpers.CalculateCheckModifier(in _check, in context, actionData, in _params);
            sbyte finalDC = CheckHelpers.CalculateCheckDC(in _check, in context, actionData, in _params);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            _result = diceManager.RollCheck(finalBonus, finalDC);
        }

        public void OverrideResult(CheckResult result)
        {
            _result = result;
        }

        public void ApplyEffects(in PFActionContext context)
        {
            ConditionContext conditionContext = new ConditionContext
            {
                Source = context.Source,
                Target = context.MainTarget
            };

            EffectContext effectContext = new EffectContext
            {
                Check = _check,
                Source = context.Source,
                Target = context.MainTarget,
                DamageDealt = 0,
                CheckResult = _result,
                ActionGuid = _actionGuid
            };

            ApplyEffects(in conditionContext, ref effectContext);
        }

        public void ApplyEffects(in ConditionContext conditionContext, ref EffectContext effectContext)
        {
            // Perform common effects
            if (_effectBlock.CommonEffects != null)
            {
                PerformListOfEffects(in conditionContext, ref effectContext, _effectBlock.CommonEffects);
            }

            // Perform effects for result
            List<ConditionalEffect> resultEffects = CheckHelpers.GetEffectsToApplyFromResult(_effectBlock, _result);
            if (resultEffects != null)
            {
                PerformListOfEffects(in conditionContext, ref effectContext, resultEffects);
            }

            // NOTE: We ignore common effects here as they often count things like applying immunities
            // In those cases we still want to make sure to show the 'Saved' text
            if (resultEffects == null || resultEffects.Count == 0)
            {
                HandleNoEffects(in effectContext);
            }
        }

        void PerformListOfEffects(in ConditionContext conditionContext, ref EffectContext effectContext, List<ConditionalEffect> effectList)
        {
            foreach (ConditionalEffect effect in effectList)
            {
                if (effect.Condition == null || effect.Condition.Evaluate(conditionContext))
                {
                    effect.Effect.ApplyEffect(ref effectContext);
                }
            }
        }

        void HandleNoEffects(in EffectContext context)
        {
            if (!_effectBlock.HasNonCommonEffects())
                return;

            if((ProficiencyHelpers.IsSavingThrow(_check.CheckProficiency) || ProficiencyHelpers.IsSkillCheck(_check.CheckProficiency)) && context.Target.CharacterTarget)
            {
                GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                globalPopups.InfoText.Spawn(context.Target.CharacterTarget.GetPosAtTopOfCharacter(), "Saved", context.Target.CharacterTarget.transform);
            }
        }
    }
}
