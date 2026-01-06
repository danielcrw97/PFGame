using PFGame.Serialization;
using PFGame.VFX;
using Unity.VisualScripting;
using UnityEngine;

namespace PFGame.Character
{
    // In order from best -> worst
    public enum Relationship : byte
    {
        Enemy,
        Neutral,
        Ally,
        Member
    }

    public class RelationshipComponent : MonoBehaviour, IDynamicallyLoadedCharacter
    {
        HighlightController _highlightController;
        Relationship _partyRelationship;

        public Relationship GetPartyRelationship()
        {
            return _partyRelationship;
        }

        public void SetRelationshipToParty(Relationship relationship)
        {
            if(_highlightController)
            {
                _highlightController.SetSettingsForPartyRelationship(relationship);
            }

            _partyRelationship = relationship;
        }

        public void OnFinishedLoad()
        {
            TryGetComponent<HighlightController>(out _highlightController);

            if (TryGetComponent<PFHero>(out PFHero hero))
            {
                SetRelationshipToParty(Relationship.Member);
            }
            else
            {
                SetRelationshipToParty(Relationship.Enemy);
            }
        }

        // TODO dcrowe We could make this more interesting with faction type data
        // This means you could have two neutral/enemy factions fighting each other who have the same opinion on the player
        public Relationship GetRelationshipToCharacter(PFCharacter target)
        {
            Relationship targetPartyRelationship = target.RelationshipComponent.GetPartyRelationship();
            Relationship partyRelationship = GetPartyRelationship();
            return GetRelationshipFromPartyRelationships(partyRelationship, targetPartyRelationship);
            
        }

        Relationship GetRelationshipFromPartyRelationships(Relationship partyRelationship1, Relationship partyRelationship2)
        {
            if((partyRelationship1 == Relationship.Enemy && partyRelationship2 >= Relationship.Ally) || 
                (partyRelationship2 == Relationship.Enemy && partyRelationship1 >= Relationship.Ally))
            {
                return Relationship.Enemy;
            }

            if(partyRelationship1 == partyRelationship2)
            {
                if (partyRelationship1 == Relationship.Ally)
                    return Relationship.Ally;

                if (partyRelationship1 == Relationship.Member)
                    return Relationship.Member;
            }

            return Relationship.Neutral;
        }
    }
}
