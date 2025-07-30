using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "PFConditionIsEnemy", menuName = "Scriptable Objects/Conditions/IsEnemy")]
    public class PFConditionIsEnemy : PFCondition
    {
        public override bool Evaluate(PFConditionContext context)
        {
            if (!context.Target)
                return false;

            RelationshipComponent relationshipComponent = context.Target.GetComponent<RelationshipComponent>();
            if (!relationshipComponent)
                return false;

            return relationshipComponent.GetPartyRelationship() == PartyRelationship.Enemy;
        }
    }
}
