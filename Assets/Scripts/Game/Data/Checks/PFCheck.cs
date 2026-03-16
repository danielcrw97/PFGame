using Data;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
using PFGame.Dice;
using PFGame.Weapon;
using System;
using System.Collections.Generic;
using System.Net;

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
        public WeaponType WeaponType;
        public WeaponTraits WeaponTraits;
        public sbyte ForcedProfModifier;
        public bool ForceProfModifier;
        public bool IsPreview;
    }

    public struct PFCheckMaker
    {
        PFCheck _check;
        EffectBlock _effectBlock;
        CheckParams _params;
        Guid _actionGuid;

        Dictionary<int, CheckResult> _targetResults;

        // TODO dcrowe - Map of targets to results!

        public PFCheckMaker(in PFCheck checkToMake, in EffectBlock effectBlock, CheckParams checkParams, Guid actionGuid)
        {
            _check = checkToMake;
            _effectBlock = effectBlock;
            _params = checkParams;
            _actionGuid = actionGuid;

            _targetResults = new Dictionary<int, CheckResult>();
        }

        public PFCheckMaker(in PFCheck checkToMake, in EffectBlock effectBlock, CheckParams checkParams, Guid actionGuid, Dictionary<int, CheckResult> targetResults)
        {
            _check = checkToMake;
            _effectBlock = effectBlock;
            _params = checkParams;
            _actionGuid = actionGuid;

            _targetResults = targetResults;
        }

        public void MakeCheck(in PFActionContext context)
        {
            if(context.AllTargets != null)
            {
                foreach(PFTarget target in context.AllTargets)
                {
                    MakeCheckForTarget(in context, target);
                }
            }
            else
            {
                MakeCheckForTarget(in context, context.MainTarget);
            }
        }

        public void ApplyEffects(in PFActionContext context, in EffectApplicationContext applicationContext = default)
        {
            if (context.AllTargets != null)
            {
                int targetIdentifier = 0;
                foreach (PFTarget target in context.AllTargets)
                {
                    ++targetIdentifier;
                    ApplyEffectsToTarget(in context, target, (EffectTargetIdentifier)targetIdentifier, in applicationContext);
                }
            }
            else
            {
                ApplyEffectsToTarget(in context, context.MainTarget, EffectTargetIdentifier.All, in applicationContext);
            }
        }

        public void ApplyEffectsToTarget(in PFActionContext context, PFTarget target, EffectTargetIdentifier targetIdentifier, in EffectApplicationContext applicationContext)
        {
            CheckResult targetResult = TryGetResultsForTarget(target);

            ConditionContext conditionContext = new ConditionContext
            {
                Source = context.Source,
                Target = target
            };

            EffectContext effectContext = new EffectContext
            {
                ActionContext = context,
                ApplicationContext = applicationContext,
                Check = _check,
                Source = context.Source,
                Target = target,
                TargetIdentifier = targetIdentifier,
                DamageDealt = 0,
                TargetResult = targetResult,
                AllResults = _targetResults,
                ActionGuid = _actionGuid
            };

            ApplyEffectsToTarget(in conditionContext, ref effectContext);
        }

        public void ApplyEffectsToTarget(in ConditionContext conditionContext, ref EffectContext effectContext)
        {
            // Perform common effects
            if (_effectBlock.CommonEffects != null)
            {
                PerformListOfEffects(in conditionContext, ref effectContext, _effectBlock.CommonEffects);
            }

            // Perform effects for result
            List<ConditionalEffect> resultEffects = CheckHelpers.GetEffectsToApplyFromResult(_effectBlock, effectContext.TargetResult);
            if (resultEffects != null)
            {
                PerformListOfEffects(in conditionContext, ref effectContext, resultEffects);
            }

            if(effectContext.Target.CharacterTarget)
            {
                // NOTE: We ignore common effects here as they often count things like applying immunities
                // In those cases we still want to make sure to show the 'Saved' text
                if ((resultEffects == null || resultEffects.Count == 0) && effectContext.DamageDealt == 0)
                {
                    HandleNoEffects(in effectContext);
                }
            }
        }

        public CheckResult TryGetResultsForTarget(PFTarget target)
        {
            if (!target.CharacterTarget)
                return CheckResult.Success;

            if (_targetResults.TryGetValue(target.CharacterTarget.gameObject.GetInstanceID(), out CheckResult checkResult))
                return checkResult;

            GameLogger.LogWarning(string.Format("PFCheckHelper::TryGetResultsForTarget - No check result found for target {0}", target.CharacterTarget.gameObject.name));
            return CheckResult.Failure;
        }

        void MakeCheckForTarget(in PFActionContext context, PFTarget target)
        {
            if (!target.CharacterTarget)
                return;

            if (_check.CheckProficiency == PFProficiency.None)
            {
                _targetResults[target.CharacterTarget.gameObject.GetInstanceID()] = CheckResult.Success;
                return;
            }

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_actionGuid);

            sbyte finalBonus = CheckHelpers.CalculateCheckModifier(target.CharacterTarget, in _check, in context, actionData, in _params);
            sbyte finalDC = CheckHelpers.CalculateCheckDC(target.CharacterTarget, in _check, in context, actionData, in _params);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            CheckResult result = diceManager.RollCheck(finalBonus, finalDC);

            _targetResults[target.CharacterTarget.gameObject.GetInstanceID()] = result;
        }

        void PerformListOfEffects(in ConditionContext conditionContext, ref EffectContext effectContext, List<ConditionalEffect> effectList)
        {
            foreach (ConditionalEffect effect in effectList)
            {
                if (effect.TargetIdentifier != EffectTargetIdentifier.All && effect.TargetIdentifier != effectContext.TargetIdentifier)
                    continue;

                if (effect.Condition == null || effect.Condition.Evaluate(conditionContext))
                {
                    effect.Effect.ApplyEffect(ref effectContext);
                }
            }
        }

        void HandleNoEffects(in EffectContext context)
        {
            if (!_effectBlock.TargetHasSaveableEffects(context.TargetIdentifier))
                return;

            if ((ProficiencyHelpers.IsSavingThrow(_check.CheckProficiency) || ProficiencyHelpers.IsSkillCheck(_check.CheckProficiency)) && context.Target.CharacterTarget)
            {
                GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                globalPopups.InfoText.Spawn(context.Target.CharacterTarget.GetPosAtTopOfCharacter(), "Saved", context.Target.CharacterTarget.transform);
            }
        }
    }
    
    public class FlatCheckMaker
    {
        int _flatDC;
        CheckResult _result;
        public CheckResult Result => _result;
        public FlatCheckMaker(int flatDC)
        {
            _flatDC = flatDC;
        }

        public void MakeCheck()
        {
            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            _result = diceManager.RollCheck(0, (sbyte)_flatDC);
        }
        
        
    }
}
