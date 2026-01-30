using Pathfinding;
using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Navigation;
using PFGame.Party;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace PFGame.Player
{
    public class PlayerEncounterState : PlayerState
    {
        InputAction _selectAction;

        LayerMask _navigatableLayer;

        Pathfinding.Path _currentPath;
        Pathfinding.Path _currentPathToTarget;

        Pathfinding.GraphNode _currentHighlightedNode;

        PFCharacter _activeCharacter = null;
        PFCharacter _targetCharacter = null;

        public static readonly Guid s_StrideGuid = new Guid("a3047d1e-45b9-4e41-9b0a-cc7789ae18a9");

        public override void OnEnter()
        {
            base.OnEnter();

            _selectAction = InputSystem.actions.FindAction("Select");

            _navigatableLayer = (1 << LayerMask.NameToLayer("Floor")) | (1 << LayerMask.NameToLayer("Stairs"));
        }

        public override void OnExit()
        {
            base.OnExit();

            ClearCurrentPath();
            ClearTargetCharacter();

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            gridVisualsManager.ClearMoveTarget();
        }

        public override void Process()
        {
            base.Process();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(!encounterManager.IsEncounterActive())
            {
                SwitchToState(new PlayerDefaultState());
                return;
            }

            if(!encounterManager.IsPlayersTurn())
            {
                SwitchToState(new PlayerWaitForTurnState());
                return;
            }

            PFCharacter activeCharacter = encounterManager.GetActiveCharacter();
            if(activeCharacter != _activeCharacter)
            {
                _activeCharacter = activeCharacter;

                GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
                partyManager.ControlCharacter(activeCharacter);
            }

            PFTaskComponent taskComponent = activeCharacter.GetComponent<PFTaskComponent>();
            Unity.Assertions.Assert.IsNotNull(taskComponent, string.Format("PlayerEncounterState::Process - " +
                "{0} is missing task component.", activeCharacter.GetData().Name));

            PFCombatComponent combatComponent = activeCharacter.CombatComponent;
            Unity.Assertions.Assert.IsNotNull(combatComponent, string.Format("PlayerEncounterState::Process - {0} is missing combat component",
                activeCharacter.GetData().Name));

            byte remainingActions = combatComponent.GetRemainingActions();

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            if(selectionHit.collider)
            {
                ProcessActiveCharacterMovement(activeCharacter, taskComponent, selectionHit);
                ProcessActiveCharacterTarget(activeCharacter, selectionHit);
            }
            else
            {
                ClearCurrentPath();
                ClearTargetCharacter();
            }

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            if(_currentHighlightedNode != null)
            {
                gridVisualsManager.SetMoveTargetNode(_currentHighlightedNode);
            }
            else if(_currentPathToTarget != null)
            {
                gridVisualsManager.SetMoveTargetNode(_currentPathToTarget.path[_currentPathToTarget.path.Count - 1]);
            }
            else
            {
                gridVisualsManager.ClearMoveTarget();
            }
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.Encounter;
        }

        void ProcessActiveCharacterMovement(PFCharacter activeCharacter, PFTaskComponent taskComponent, RaycastHit selectionHit)
        {
            NavigationComponent navComponent = activeCharacter.GetComponent<NavigationComponent>();
            Unity.Assertions.Assert.IsNotNull(navComponent, string.Format("PlayerEncounterState::Process - " +
                "{0} is missing navigation component.", activeCharacter.GetData().Name));

            if((1 << selectionHit.collider.gameObject.layer & _navigatableLayer) == 0)
            {
                ClearCurrentPath();
                return;
            }

            Pathfinding.NNInfo nearestNode = AstarPath.active.GetNearest(selectionHit.point);
            if(nearestNode.node == null)
            {
                ClearCurrentPath();
                return;
            }

            if(!navComponent.CanReachNode(nearestNode.node))
            {
                ClearCurrentPath();
                return;
            }

            Pathfinding.NNInfo characterNode = AstarPath.active.GetNearest(activeCharacter.transform.position);
            if (characterNode.node == nearestNode.node)
            {
                ClearCurrentPath();
                return;
            }

            Vector3 hoveredPos = Vector3.zero;
            if(!TryGetDestinationForNavigationHit(nearestNode, out hoveredPos))
            {
                ClearCurrentPath();
                return;
            }

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            gridVisualsManager.SetMoveTargetNode(nearestNode.node);

            if(_currentHighlightedNode != nearestNode.node)
            {
                _currentHighlightedNode = nearestNode.node;

                if (_currentPath != null)
                    _currentPath.Release(this);

                _currentPath = ABPath.Construct(_activeCharacter.transform.position, hoveredPos);
                _currentPath.Claim(this);

                navComponent.CalculatePathSyncronously(_currentPath);
            }

            if (_selectAction.WasPressedThisFrame())
            {
                if (_currentPath != null)
                {
                    PFCombatComponent combatComponent = activeCharacter.GetComponent<PFCombatComponent>();

                    float pathLength = _currentPath.GetTotalLength();
                    byte actionCost = NavigationHelpers.ConvertPathLengthToActionCost(pathLength, activeCharacter.GetCurrentSpeed());

                    ActionTaskParams strideTaskParams = new ActionTaskParams();
                    strideTaskParams.CharacterAction = new CharacterAction
                    {
                        ActionGuid = PFConstants.s_StrideGuid
                    };
                    strideTaskParams.ActionContext.Source = activeCharacter;
                    strideTaskParams.ActionContext.MainTarget = new Data.PFTarget(hoveredPos);
                    strideTaskParams.ActionContext.CalculatedPath = _currentPath;
                    strideTaskParams.ActionCostOverride = actionCost;

                    taskComponent.SetNewTask(new PerformActionTask(activeCharacter, strideTaskParams));

                    SwitchToState(new PlayerWaitForActionState(activeCharacter));
                    return;
                }
            }
        }

        void ProcessActiveCharacterTarget(PFCharacter activeCharacter, RaycastHit selectionHit)
        {
            if(_currentPath != null)
            {
                ClearTargetCharacter();
                return;
            }

            if(!selectionHit.collider.gameObject.TryGetComponent<PFCharacter>(out PFCharacter targetCharacer))
            {
                ClearTargetCharacter();
                return;
            }

            if(activeCharacter.RelationshipComponent.GetRelationshipToCharacter(targetCharacer) != Relationship.Enemy)
            {
                ClearTargetCharacter();
                return;
            }

            if(targetCharacer != _targetCharacter)
            {
                if (_currentPathToTarget != null)
                    _currentPathToTarget.Release(this);


            }
        }

        void ClearCurrentPath()
        {
            if(_currentPath != null)
                _currentPath.Release(this);

            _currentPath = null;
            _currentHighlightedNode = null;

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            gridVisualsManager.ClearMoveTarget();
        }

        void ClearTargetCharacter()
        {
            if(_currentPathToTarget != null)
                _currentPathToTarget.Release(this);

            _currentPathToTarget = null;
            _targetCharacter = null;
        }

        bool TryGetDestinationForNavigationHit(Pathfinding.NNInfo nearestNode, out Vector3 position)
        {
            position = Vector3.zero;

            if(nearestNode.node != null)
            {
                position = (Vector3)nearestNode.node.position;
                return true;
            }

            return false;
        }
    }
}
