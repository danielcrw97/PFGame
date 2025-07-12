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


    public class HighlightController : MonoBehaviour, IHoverable, IDynamicallyLoaded
    {
        HighlightEffect _hoverHighlightEffect;
        HighlightEffect _selectedHighlightEffect;

        void Awake()
        {
            _hoverHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _hoverHighlightEffect.highlighted = false;

            if(TryGetComponent<PFCharacter>(out PFCharacter character))
            {
                _selectedHighlightEffect = gameObject.AddComponent<HighlightEffect>();
                _selectedHighlightEffect.highlighted = false;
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

        public void OnSetControl()
        {
            _selectedHighlightEffect.highlighted = true;
        }

        public void OnReleaseControl()
        {
            _selectedHighlightEffect.highlighted = false;
        }

        public void SetSettingsForPartyRelationship(PartyRelationship _relationship)
        {
            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();
            switch (_relationship)
            {
                case PartyRelationship.Member:
                case PartyRelationship.Ally:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.AllyHoverHighlight);
                    _selectedHighlightEffect.ProfileLoad(highlightSettings.AllySelectedHighlight);
                    break;
                default:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.EnemyHoverHighlight);
                    _selectedHighlightEffect.ProfileLoad(highlightSettings.EnemySelectedHighlight);
                    break;
            }
        }
    }
}
