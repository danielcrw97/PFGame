using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public enum CheckFlags
    {
        CritSuccessUsesSucessEffects = 1 << 0,
        CritFailUsesFailEffects = 1 << 1,
    }

    public enum CheckType
    {
        WeaponAttackRoll,
        SecondaryWeaponAttackRoll,
        FortitudeSave,
        ReflexSave,
        WillSave,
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
        public CheckType Check;
        public ContextualCharacterEnum ContextualCharacter;
        public byte StaticDC;
        public EffectBlock Effects;
    }

    public struct EffectBlock
    {
        public ConditionalEffect CritSuccessEffect;
        public ConditionalEffect SuccessEffect;
        public ConditionalEffect FailureEffect;
        public ConditionalEffect CritFailureEffect;
    }

    public static class CheckHelpers
    {

    }
}
