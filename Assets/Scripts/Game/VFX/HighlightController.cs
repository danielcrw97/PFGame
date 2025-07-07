using Data;
using HighlightPlus;
using PFGame.Character;
using PFGame.Player;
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


    public class HighlightController : MonoBehaviour, IHoverable
    {
        List<Renderer> _renderers = new List<Renderer>();

        HighlightEffect _highlightEffect;

        void Awake()
        {
            GetComponentsInChildren<Renderer>(_renderers);
            _highlightEffect = gameObject.AddComponent<HighlightEffect>();
        }

        public void OnHoverStart()
        {
            _highlightEffect.highlighted = true;
        }

        public void OnHoverEnd()
        {
            _highlightEffect.highlighted = false;
        }

        public void SetSettingsForPartyRelationship(PartyRelationship _relationship)
        {
            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();
            switch (_relationship)
            {
                case PartyRelationship.Member:
                case PartyRelationship.Ally:
                    _highlightEffect.profile = highlightSettings.AllyHighlightSelection;
                    break;
                default:
                    break;
            }
        }
    }
}
