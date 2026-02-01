using Pathfinding;
using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Navigation;
using PFGame.Party;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.Player
{
    public class PlayerEncounterState : PlayerState
    {
        InputAction _selectAction;

        LayerMask _navigatableLayer;

        Pathfinding.Path _currentPath;
        Pathfinding.GraphNode _currentHighlightedNode;

        Pathfinding.ABPath _currentPathToTarget;
        PFCharacter _targetCharacter = null;
        int _pathCost = 0;
        bool _targetValid = false;
        string _invalidTargetReason;

        PFCharacter _activeCharacter = null;

        static List<TargetSelectionDisplayParams> s_displayTargetsList = new List<TargetSelectionDisplayParams>();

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

            s_displayTargetsList.Clear();

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            if(_currentPath != null)
            {
                gridVisualsManager.SetMoveTargetNode(_currentHighlightedNode);
            }
            else if(_currentPathToTarget != null)
            {
                gridVisualsManager.SetMoveTargetNode(_currentPathToTarget.path[_currentPathToTarget.path.Count - 1]);

                int successPercentage = 0;
                if (_targetValid)
                {
                    ref readonly ActionData strikeData = ref GuidManagerMap.ActionManager.GetGuidObject(PFConstants.s_StrikeGuid);
                    successPercentage = Mathf.RoundToInt(ActionHelpers.EstimateActionSuccessChance(in strikeData, activeCharacter, _targetCharacter) * 100.0f);
                }

                s_displayTargetsList.Add(new TargetSelectionDisplayParams
                {
                    CurrentTarget = _targetCharacter,
                    IsValidTarget = _targetValid,
                    TotalActionCost = (byte)(_pathCost + 1),
                    SuccessPercentage = successPercentage,
                    InvalidTargetReason = _invalidTargetReason != null ? _invalidTargetReason : ""
                });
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

        public override PlayerUIModel GetUIModel()
        {
            return new PlayerUIModel
            {
                HideCharacterHUD = false,
                DisplayTargets = s_displayTargetsList,
                HasInvalidTarget = _targetCharacter != null && !_targetValid,
                IsAttack = _targetCharacter != null
            };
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

                if (_currentPath.CompleteState != PathCompleteState.Complete)
                    _currentPath = null;
            }

            if (_selectAction.WasPressedThisFrame() && _currentPath != null)
            {
                PFCombatComponent combatComponent = activeCharacter.GetComponent<PFCombatComponent>();

                float pathLength = _currentPath.GetTotalLength();
                byte actionCost = NavigationHelpers.ConvertPathLengthToActionCost(_currentPath, pathLength, activeCharacter.GetCurrentSpeed());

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

        void ProcessActiveCharacterTarget(PFCharacter activeCharacter, RaycastHit selectionHit)
        {
            if (_currentPath != null)
            {
                ClearTargetCharacter();
                return;
            }

            if (!selectionHit.collider.gameObject.TryGetComponent<PFCharacter>(out PFCharacter targetCharacter))
            {
                ClearTargetCharacter();
                return;
            }

            if (activeCharacter.RelationshipComponent.GetRelationshipToCharacter(targetCharacter) != Relationship.Enemy)
            {
                ClearTargetCharacter();
                return;
            }

            if (targetCharacter != _targetCharacter)
            {
                if (_currentPathToTarget != null)
                    _currentPathToTarget.Release(this);

                _currentPathToTarget = ABPath.Construct(_activeCharacter.transform.position, targetCharacter.transform.position);
                _currentPathToTarget.Claim(this);

                int strikeReach = CombatHelpers.GetMeleeReach(activeCharacter);
                activeCharacter.NavigationComponent.CalculatePathWithinRangeAndLoS(targetCharacter.transform.position, strikeReach, _currentPathToTarget);

                _pathCost = _currentPathToTarget != null ? NavigationHelpers.ConvertPathLengthToActionCost(_currentPathToTarget, _currentPathToTarget.GetTotalLength(), activeCharacter.GetCurrentSpeed()) : 0;

                _targetCharacter = targetCharacter;

                ProcessTargetValidity(activeCharacter);
            }

            if (_selectAction.WasPressedThisFrame() && _targetValid && _currentPathToTarget != null)
            {
                List<CharacterAction> actionsToPerform = new List<CharacterAction>(2);
                actionsToPerform.Add(new CharacterAction(PFConstants.s_StrideGuid));
                actionsToPerform.Add(new CharacterAction(PFConstants.s_StrikeGuid));

                PFActionContext actionContext = new PFActionContext
                {
                    Source = activeCharacter,
                    MainTarget = new PFTarget(targetCharacter),
                    CalculatedPath = _currentPathToTarget,
                };

                MultiActionTaskParams actionParams = new MultiActionTaskParams
                {
                    ActionContext = actionContext,
                    ActionsToPerform = actionsToPerform,
                    TotalActionCost = (byte)(_pathCost + 1)
                };

                activeCharacter.TaskComponent.SetNewTask(new PerformMultiActionTask(activeCharacter, actionParams));

                SwitchToState(new PlayerWaitForActionState(activeCharacter));
                return;
            }
        }

        void ProcessTargetValidity(PFCharacter activeCharacter)
        {
            byte actionsRemaining = activeCharacter.CombatComponent.GetRemainingActions();
            if (actionsRemaining < (_pathCost + 1))
            {
                _targetValid = false;
                _invalidTargetReason = ActionHelpers.GetInvalidTargetReasonString(InvalidTargetReason.NotEnoughActions, false);
                return;
            }

            if(_currentPathToTarget == null || _currentPathToTarget.CompleteState != PathCompleteState.Complete)
            {
                _targetValid = false;
                _invalidTargetReason = ActionHelpers.GetInvalidTargetReasonString(InvalidTargetReason.NoPath, false);
                return;
            }

            ref readonly ActionData strikeAction = ref GuidManagerMap.ActionManager.GetGuidObject(PFConstants.s_StrikeGuid);
            ActionHelperFlags helperFlags = ActionHelperFlags.IgnoreRange | ActionHelperFlags.IgnoreLoS;
            if(!ActionHelpers.IsCharacterValidActionTarget(activeCharacter, _targetCharacter, new CharacterAction(PFConstants.s_StrikeGuid), in strikeAction, helperFlags, out InvalidActionOutput invalidOutput))
            {
                _targetValid = false;
                _invalidTargetReason = ActionHelpers.GetInvalidTargetReasonString(invalidOutput.Reason, invalidOutput.Inverse);
                return;
            }

            _targetValid = true;
            _invalidTargetReason = "";
        }

        void ClearCurrentPath()
        {
            if(_currentPath != null)
                _currentPath.Release(this);

            _currentPath = null;
            _currentHighlightedNode = null;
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
