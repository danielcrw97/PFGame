using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    public class PFConditionIsEnemy : PFCondition
    {
        public override bool Evaluate(PFConditionContext context)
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
