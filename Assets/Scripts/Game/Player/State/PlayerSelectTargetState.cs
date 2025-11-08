using PFGame.AI;
using PFGame.Character;
using PFGame.Data;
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
        }

        public override void Process()
        {
            base.Process();

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            if (!selectionHit.collider)
                return;

            bool validTargetForSelection = false;
            if(selectionHit.collider.TryGetComponent<PFCharacter>(out PFCharacter targetCharacter))
            {
                PFConditionContext conditionContext = new PFConditionContext
                {
                    Source = _params.SourceCharacter,
                    Target = targetCharacter
                };
                validTargetForSelection = _actionData.TargetCondition != null ? _actionData.TargetCondition.Evaluate(conditionContext) : true;
            }

            if (validTargetForSelection && _selectAction.WasPressedThisFrame())
            {
                if(_params.SourceCharacter.TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
                {
                    PFActionContext actionContext = new PFActionContext
                    {
                        Source = _params.SourceCharacter,
                        MainTarget = targetCharacter
                    };

                    ActionTaskParams taskParams = new ActionTaskParams
                    {
                        ActionContext = actionContext,
                        ActionGuid = _params.ActionGuid,
                    };

                    taskComponent.SetNewTask(new PerformActionTask(_params.SourceCharacter, taskParams));

                    SwitchToState(new PlayerWaitForActionState(_params.SourceCharacter));
                    return;
                }
            }
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }
    }
}
