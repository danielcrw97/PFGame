using PFGame.Serialization;
using PFGame.VFX;
using UnityEngine;

namespace PFGame.Character
{
    // In order from best -> worst
    public enum PartyRelationship
    {
        Enemy,
        Neutral,
        Ally,
        Member
    }

    public class RelationshipComponent : MonoBehaviour, IDynamicallyLoadedCharacter
    {
        HighlightController _highlightController;
        PartyRelationship _relationship;

        public PartyRelationship GetPartyRelationship()
        {
            return _relationship;
        }

        public void SetRelationship(PartyRelationship relationship)
        {
            if(_highlightController)
            {
                _highlightController.SetSettingsForPartyRelationship(relationship);
            }

            _relationship = relationship;
        }

        public void OnFinishedLoad()
        {
            TryGetComponent<HighlightController>(out _highlightController);

            if (TryGetComponent<PFHero>(out PFHero hero))
            {
                SetRelationship(PartyRelationship.Member);
            }
            else
            {
                SetRelationship(PartyRelationship.Enemy);
            }
        }
    }
}
