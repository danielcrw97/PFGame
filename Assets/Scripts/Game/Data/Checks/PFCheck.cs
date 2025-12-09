using PFGame.Character;
using PFGame.Dice;
using System.Collections.Generic;
using Unity.VisualScripting;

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

    public struct CheckContext
    {
        public PFCharacter Source;
        public PFTarget Target;
    }

    public struct PFCheckMaker
    {
        PFCheck _check;
        CheckResult _result;

        // TODO dcrowe - Map of targets to results!

        public PFCheckMaker(PFCheck checkToMake)
        {
            _check = checkToMake;
            _result = CheckResult.Failure;
        }

        public void MakeCheck(in PFActionContext context)
        {
            // Auto succeed effects that require no roll!
            if(_check.CheckProficiency == PFProficiency.None)
            {
                _result = CheckResult.Success;
                return;
            }

            // TODO have all targets make check for say AOE spell
            PFCharacter characterPerformingCheck = _check.CharacterToPerformCheck == ContextualCharacterEnum.Source ? context.Source : context.MainTarget.CharacterTarget;
            if (!characterPerformingCheck)
                return;

            sbyte profBonus = characterPerformingCheck.CalculateProficiencyBonus(_check.CheckProficiency);
            // Apply status modifiers
            // Apply MAP if attack

            sbyte checkDC = characterPerformingCheck.CalculateProficiencyDC(_check.DCProficiency);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            _result = diceManager.RollCheck(profBonus, checkDC);
        }

        public void ApplyEffects(in PFActionContext context)
        {
            List<ConditionalEffect> effectsToApply = null;

            if(effectsToApply != null)
            {
                foreach(ConditionalEffect effect in effectsToApply)
                {
                    CheckContext checkContext = new CheckContext
                    {
                        Source = context.Source,
                        Target = context.MainTarget
                    };

                    if(effect.Condition == null || effect.Condition.Evaluate(checkContext))
                    {
                        effect.Effect.ApplyEffect(checkContext);
                    }
                }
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
