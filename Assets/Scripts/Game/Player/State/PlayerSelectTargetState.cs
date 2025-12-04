using Library.Math;
using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Navigation;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.Player
{
    public struct SelectTargetParams
    {
        public PFCharacter SourceCharacter;
        public Guid ActionGuid;
    }

    public class PlayerSelectTargetState : PlayerState
    {
        InputAction _selectAction;
        InputAction _backAction;

        SelectTargetParams _params;
        ActionData _actionData;

        public PlayerSelectTargetState(SelectTargetParams selectTargetParams)
        {
            _params = selectTargetParams;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if(!GuidManagerMap.ActionManager.TryGetGuidObject(_params.ActionGuid, out _actionData))
            {
                Debug.LogError(string.Format("PlayerSelectTargetParams::OnEnter - No action data for action with guid {0}", _params.ActionGuid.ToString()));
                ReturnToDefaultState();
                return;
            }

            _selectAction = InputSystem.actions.FindAction("Select");
            _backAction = InputSystem.actions.FindAction("Back");
        }

        public override void Process()
        {
            base.Process();

            if(_backAction.WasPressedThisFrame())
            {
                ReturnToDefaultState();
                return;
            }

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            if (!selectionHit.collider)
                return;

            bool validTargetForSelection = false;
            if(selectionHit.collider.TryGetComponent<PFCharacter>(out PFCharacter targetCharacter))
            {
                validTargetForSelection = IsTargetValid(targetCharacter);
            }

            if (validTargetForSelection && _selectAction.WasPressedThisFrame())
            {
                if(_params.SourceCharacter.TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
                {
                    PFActionContext actionContext = new PFActionContext
                    {
                        ActionGuid = _params.ActionGuid,
                        Source = _params.SourceCharacter,
                        MainTarget = new PFTarget(targetCharacter)
                    };

                    ActionTaskParams taskParams = new ActionTaskParams
                    {
                        ActionContext = actionContext,
                    };

                    taskComponent.SetNewTask(new PerformActionTask(_params.SourceCharacter, taskParams));

                    SwitchToState(new PlayerWaitForActionState(_params.SourceCharacter));
                    return;
                }
            }
        }

        bool IsTargetValid(PFCharacter targetCharacter)
        {
            PFConditionContext conditionContext = new PFConditionContext
            {
                Source = _params.SourceCharacter,
                Target = new PFTarget(targetCharacter)
            };

            if(_actionData.TargetCondition != null && !_actionData.TargetCondition.Evaluate(conditionContext))
            {
                return false;
            }

            int actionRange = ActionHelpers.GetRangeForAction(_params.SourceCharacter, _actionData);

            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            int numNodes = Mathf.RoundToInt(actionRange / NavigationHelpers.SpeedPerNode);

            const float realDistOffset = 0.05f;
            float maxRealDist = (gridNodeSize * numNodes) + realDistOffset;
            if (targetCharacter.transform.position.GetXZDist(_params.SourceCharacter.transform.position) >= maxRealDist)
            {
                return false;
            }

            return true;
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }

        public override int GetDisplayedActionCost()
        {
            return _actionData.ActionCost;
        }
    }
}
