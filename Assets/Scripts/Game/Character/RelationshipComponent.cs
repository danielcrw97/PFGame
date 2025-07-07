using PFGame.VFX;
using UnityEngine;

namespace PFGame.Character
{
    // In order from best -> worst
    public enum PartyRelationship
    {
        Member,
        Ally,
        Neutral,
        Enemy,
    }

    public class RelationshipComponent : MonoBehaviour
    {
        HighlightController _highlightController;
        PartyRelationship _relationship;

        void Awake()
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
    }
}
