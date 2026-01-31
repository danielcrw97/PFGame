using Data;
using NUnit.Framework;
using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Party;
using PFGame.VFX;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

namespace PFGame.Player
{
    public class PlayerDefaultState : PlayerState
    {
        InputAction _selectAction;
        InputAction _selectAllAction;

        LayerMask _navigatableLayer;

        static List<PFHero> _orderedPartyMemebers = new List<PFHero>(4);

        public override void OnEnter()
        {
            base.OnEnter();

            _selectAction = InputSystem.actions.FindAction("Select");
            _selectAllAction = InputSystem.actions.FindAction("SelectAll");

            // TODO dcrowe - Put this into data
            _navigatableLayer = (1 << LayerMask.NameToLayer("Floor")) | (1 << LayerMask.NameToLayer("Stairs"));
        }

        public override void Process()
        {
            base.Process();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.IsEncounterActive())
            {
                SwitchToState(new PlayerEncounterState());
                return;
            }

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            if(_selectAllAction.WasPressedThisFrame())
            {
                GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
                partyManager.ControlEntireParty();
            }

            if (selectionHit.collider && _selectAction.WasPressedThisFrame())
            {
                // TODO check if this is selectable somehow and run logic (e.g. player moves to entity and loots)
                if(selectionHit.collider.gameObject.TryGetComponent<IInteractable>(out IInteractable interactable))
                {
                    interactable.OnSelected();
                }
                else if((1 << selectionHit.collider.gameObject.layer & _navigatableLayer) != 0)
                {
                    MoveParty(selectionHit);
                }
            }
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.Default;
        }

        public override PlayerUIModel GetUIModel()
        {
            return new PlayerUIModel();
        }

        void MoveParty(RaycastHit selectionHit)
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.GetOrderedControlledPartyMembers(ref _orderedPartyMemebers);

            Unity.Assertions.Assert.IsTrue(_orderedPartyMemebers.Count > 0, "PlayerDefaultState - 0 party members currently being controlled!");

            GlobalPartySettings partySettings = GlobalSOManager.GetGlobalSO<GlobalPartySettings>();

            Vector3 initialDesiredPos = selectionHit.point;

            Vector3 flatDirToPoint = initialDesiredPos - _orderedPartyMemebers[0].transform.position;
            flatDirToPoint.y = 0.0f;
            flatDirToPoint.Normalize();
            Quaternion flatDirRotation = Quaternion.LookRotation(flatDirToPoint, Vector3.up);

            for(int i = 0; i < _orderedPartyMemebers.Count; ++i)
            {
                PFHero hero = _orderedPartyMemebers[i];

                Vector2 formationOffset = partySettings.PartyFormations.Length > i ? partySettings.PartyFormations[i] : Vector2.zero;
                Vector3 formationWorldSpace = new Vector3(formationOffset.x, 0.0f, formationOffset.y);
                Vector3 formationRotated = flatDirRotation * formationWorldSpace;
                Vector3 formationPoint = selectionHit.point + formationRotated;

                Vector3 navmeshAdjustedPoint = AstarPath.active.GetNearest(formationPoint).position;
                if(hero.TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
                {
                    MoveToPositionTask moveTask = new MoveToPositionTask(hero, navmeshAdjustedPoint);
                    taskComponent.SetNewTask(moveTask);
                }

                if (hero.TryGetComponent<HighlightController>(out HighlightController highlightController))
                {
                    highlightController.TriggerDestinationHighlight(navmeshAdjustedPoint);
                }
            }

            _orderedPartyMemebers.Clear();
        }
    }
}
