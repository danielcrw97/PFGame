using PFGame.Data;
using PFGame.Health;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PFGame.Passive
{
    public enum PassiveType
    {
        Modifier,
        ExtraDamage,
        AddStatus,
        AddAction,
        ActionImmunity
    }

    public abstract class PFPassive
    {
        public virtual void OnApply() { }

        public virtual void OnRemove() { }

        public abstract PassiveType GetPassiveType();
    }

    public class PFPassiveModifier : PFPassive
    {
        public PFModifier Modifier;
        public PFEffect[] OnApplyEffects;

        public override PassiveType GetPassiveType()
        {
            return PassiveType.Modifier;
        }
    }

    public class PFPassiveDealExtraDamage : PFPassive
    {
        public PFCondition Condition;
        public DamageRoll ExtraDamage;

        public override PassiveType GetPassiveType()
        {
            return PassiveType.ExtraDamage;
        }
    }

    public class PFPassiveAddStatus : PFPassive
    {
        public GuidObjectRef<StatusSO> Status;

        public override PassiveType GetPassiveType()
        {
            return PassiveType.AddStatus;
        }
    }

    public class PFPassiveAddAction : PFPassive
    {
        public GuidObjectRef<ActionSO> Action;

        public override PassiveType GetPassiveType()
        {
            return PassiveType.AddAction;
        }
    }

    public class PFPassiveActionImmunity : PFPassive
    {
        public GuidObjectRef<ActionSO> ActionGuid;

        public override PassiveType GetPassiveType()
        {
            return PassiveType.ActionImmunity;
        }
    }
}
