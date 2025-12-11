using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    public class PFConditionNot : PFCondition
    {
        public PFCondition Condition;

        public override bool Evaluate(EffectContext context)
        {
            if (Condition == null)
                return false;

            return !Condition.Evaluate(context);
        }
    }

    public class PFConditionIsSelf : PFCondition
    {
        public override bool Evaluate(EffectContext context)
        {
            return context.Target.CharacterTarget != null && (context.Target.CharacterTarget == context.Source);
        }
    }

    public class PFConditionIsEnemy : PFCondition
    {
        public override bool Evaluate(EffectContext context)
        {
            if (!context.Target.CharacterTarget)
                return false;

            RelationshipComponent relationshipComponent = context.Target.CharacterTarget.GetComponent<RelationshipComponent>();
            if (!relationshipComponent)
                return false;

            return relationshipComponent.GetPartyRelationship() == PartyRelationship.Enemy;
        }
    }
}
