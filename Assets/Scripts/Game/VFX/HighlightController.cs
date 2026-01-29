using Data;
using HighlightPlus;
using PFGame.Character;
using PFGame.Combat;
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

        Transform _destinationTransform;
        HighlightEffect _destinationHighlightEffect;

        HighlightEffect _gridOutlineEffect;

        Vector3 _destinationHighlightPos;

        const int _destinationPriority = -9;
        const int _hoverPriority = -11;
        const int _selectedPriority = -10;

        int _hoverRefCount = 0;

        static List<MeshRenderer> _meshesToUse = new List<MeshRenderer>();

        void Awake()
        {
            MeshRenderer firstMeshRenderer = GetComponentInChildren<MeshRenderer>();
            _meshesToUse.Add(firstMeshRenderer);

            _hoverHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _hoverHighlightEffect.highlighted = false;
            _hoverHighlightEffect.sortingPriority = _hoverPriority;

            GameObject gridOutlineObject = new GameObject("GridOutline");
            gridOutlineObject.transform.SetParent(transform);
            _gridOutlineEffect = gridOutlineObject.AddComponent<HighlightEffect>();
            _gridOutlineEffect.highlighted = false;
            _gridOutlineEffect.SetTargets(gridOutlineObject.transform, _meshesToUse.ToArray());

            if(TryGetComponent<PFHero>(out PFHero character))
            {
                SetupPlayableCharacterHighlights();
            }

            _meshesToUse.Clear();
        }

        void OnDestroy()
        {
            if (TryGetComponent<PFPartyMember>(out PFPartyMember partyComp))
            {
                partyComp.OnSetControlled -= OnSetControl;
                partyComp.OnClearControlled -= OnReleaseControl;
            }

            if (TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.AddedToEncounterEvent -= OnEncounterStart;
                combatComp.RemovedFromEncounterEvent -= OnEncounterEnd;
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

            if (TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.AddedToEncounterEvent += OnEncounterStart;
                combatComp.RemovedFromEncounterEvent += OnEncounterEnd;
            }
        }

        public void OnHoverStart()
        {
            IncrementHoverCount();
        }

        public void OnHoverEnd()
        {
            DecrementHoverCount();
        }

        public void IncrementHoverCount()
        {
            _hoverRefCount++;

            _hoverHighlightEffect.highlighted = true;
        }

        public void DecrementHoverCount()
        {
            _hoverRefCount = Mathf.Max(_hoverRefCount - 1, 0);

            if(_hoverRefCount == 0)
            {
                _hoverHighlightEffect.highlighted = false;
            }
        }

        public void TriggerDestinationHighlight(Vector3 destinationPos)
        {
            if(_destinationHighlightEffect)
            {
                _destinationTransform.position = destinationPos;
                _destinationHighlightEffect.highlighted = true;
            }
        }

        public void ClearDestinationHighlight()
        {
            if (_destinationHighlightEffect)
            {
                _destinationHighlightEffect.highlighted = false;
            }
        }

        public void SetSettingsForPartyRelationship(Relationship _relationship)
        {
            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();

            if (!highlightSettings)
                return;

            switch (_relationship)
            {
                case Relationship.Member:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.PartyHoverHighlight);
                    _selectedHighlightEffect.ProfileLoad(highlightSettings.PartySelectedRing);
                    _destinationHighlightEffect.ProfileLoad(highlightSettings.PartyDestinationDecal);
                    _gridOutlineEffect.ProfileLoad(highlightSettings.PartyGridOutline);
                    break;
                case Relationship.Ally:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.PartyHoverHighlight);
                    _gridOutlineEffect.ProfileLoad(highlightSettings.AllyGridOutline);
                    break;
                default:
                    _hoverHighlightEffect.ProfileLoad(highlightSettings.EnemyHoverHighlight);
                    _gridOutlineEffect.ProfileLoad(highlightSettings.EnemyGridOutline);
                    break;
            }
        }

        void SetupPlayableCharacterHighlights()
        {
            _selectedHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _selectedHighlightEffect.highlighted = false;
            _selectedHighlightEffect.sortingPriority = _selectedPriority;


            _destinationTransform = new GameObject("DestinationTransform").transform;
            _destinationHighlightEffect = gameObject.AddComponent<HighlightEffect>();
            _destinationHighlightEffect.targetFXCenter = _destinationTransform;
            _destinationHighlightEffect.highlighted = false;
            _destinationHighlightEffect.sortingPriority = _destinationPriority;
        }

        void OnSetControl()
        {
            _selectedHighlightEffect.highlighted = true;
        }

        void OnReleaseControl()
        {
            _selectedHighlightEffect.highlighted = false;
        }

        void OnEncounterStart()
        {
            _gridOutlineEffect.highlighted = true;

            if(_selectedHighlightEffect)
            {
                _selectedHighlightEffect.highlighted = false;
            }
        }

        void OnEncounterEnd()
        {
            _gridOutlineEffect.highlighted = false;

            if(_selectedHighlightEffect && TryGetComponent<PFPartyMember>(out PFPartyMember partyComp))
            {
                _selectedHighlightEffect.highlighted = partyComp.IsControlled();
            }
        }
    }
}
