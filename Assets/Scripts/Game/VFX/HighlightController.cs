using Data;
using HighlightPlus;
using PFGame.Character;
using PFGame.Party;
using PFGame.Player;
using PFGame.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.VFX
{
    enum HighlightType
    {
        Party,
        Ally,
        Enemy,
        Neutral
    }


    public class HighlightController : MonoBehaviour, IHoverable, IDynamicallyLoadedCharacter
    {
        HighlightEffect _hoverHighlightEffect;
        HighlightEffect _selectedHighlightEffect;

        HighlightEffect _destinationHighlightEffect;

        void Awake()
        {
            _hoverHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _hoverHighlightEffect.highlighted = false;

            if(TryGetComponent<PFHero>(out PFHero character))
            {
                SetupPlayableCharacterHighlights();
            }
        }

        void OnDestroy()
        {
            if (TryGetComponent<PFPartyMember>(out PFPartyMember partyComp))
            {
                partyComp.OnSetControlled -= OnSetControl;
                partyComp.OnClearControlled -= OnReleaseControl;
            }

        }

        public void OnFinishedLoad()
        {
            if (TryGetComponent<PFPartyMember>(out PFPartyMember partyComp))
            {
                partyComp.OnSetControlled += OnSetControl;
                partyComp.OnClearControlled += OnReleaseControl;

                _selectedHighlightEffect.highlighted = partyComp.IsControlled();
            }
        }

        public void OnHoverStart()
        {
            _hoverHighlightEffect.highlighted = true;
        }

        public void OnHoverEnd()
        {
            _hoverHighlightEffect.highlighted = false;
        }

        public void TriggerDestinationHighlight(Vector3 destinationPos)
        {
            if(_destinationHighlightEffect)
            {
                _destinationHighlightEffect.targetFXOffset = destinationPos - transform.position;
                _destinationHighlightEffect.highlighted = true;
            }
        }

        public void UpdateDestination(Vector3 destination)
        {
            _destinationHighlightEffect.targetFXOffset = destination - transform.position;
        }

        public void ClearDestinationHighlight()
        {
            if (_destinationHighlightEffect)
            {
                _destinationHighlightEffect.highlighted = false;
            }
        }

        public void SetSettingsForPartyRelationship(PartyRelationship _relationship)
        {
            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();

            if (!highlightSettings)
                return;

            switch (_relationship)
            {
                case PartyRelationship.Member:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.AllyHoverHighlight);
                    _selectedHighlightEffect.ProfileLoad(highlightSettings.AllySelectedHighlight);
                    _destinationHighlightEffect.ProfileLoad(highlightSettings.AllyDestinationHighlight);
                    break;
                case PartyRelationship.Ally:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.AllyHoverHighlight);
                    _selectedHighlightEffect.ProfileLoad(highlightSettings.AllySelectedHighlight);
                    break;
                default:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.EnemyHoverHighlight);
                    break;
            }
        }

        void SetupPlayableCharacterHighlights()
        {
            _selectedHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _selectedHighlightEffect.highlighted = false;

            _destinationHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _destinationHighlightEffect.highlighted = false;
        }

        void OnSetControl()
        {
            _selectedHighlightEffect.highlighted = true;
        }

        void OnReleaseControl()
        {
            _selectedHighlightEffect.highlighted = false;
        }
    }
}
