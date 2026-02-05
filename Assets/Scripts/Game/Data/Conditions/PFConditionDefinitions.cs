using PFGame.Character;
using PFGame.Combat;
using UnityEngine;

namespace PFGame.Data
{
    public class PFConditionNot : PFCondition
    {
        public PFCondition Condition;

        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput output)
        {
            if (Condition == null)
                return false;

            output.Inverse = !output.Inverse;

            return !Condition.Evaluate(context);
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.None;
        }
    }

    public class PFConditionIsSelf : PFCondition
    {
        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput output)
        {
            return context.Target.CharacterTarget != null && (context.Target.CharacterTarget == context.Source);
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.IsSelf;
        }
    }

    public class PFConditionIsEnemy : PFCondition
    {
        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput output)
        {
            if (!context.Target.CharacterTarget)
                return false;

            RelationshipComponent relationshipComponent = context.Target.CharacterTarget.GetComponent<RelationshipComponent>();
            if (!relationshipComponent)
                return false;

            return relationshipComponent.GetPartyRelationship() == Relationship.Enemy;
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.IsEnemy;
        }
    }
    
    public class PFConditionHasMonsterTrait : PFCondition
    {
        public MonsterTraits MonsterTrait;
        protected override bool EvaluateInternal(ConditionContext context, ref ConditionOutput output)
        {
            if (!context.Target.CharacterTarget)
                return false;

            return CharacterHelpers.HasMonsterTrait(context.Target.CharacterTarget, MonsterTrait);
        }

        protected override InvalidTargetReason GetInvalidReason()
        {
            return InvalidTargetReason.None;
        }
    }
}
