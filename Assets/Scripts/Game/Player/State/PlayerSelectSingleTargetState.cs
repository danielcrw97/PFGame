using Library.Math;
using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Navigation;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.Player
{
    public struct SelectTargetParams
    {
        public PFCharacter SourceCharacter;
        public CharacterAction CharacterAction;
    }

    public class PlayerSelectSingleTargetState : PlayerTargetSelectionState
    {
        InputAction _selectAction;
        InputAction _backAction;

        SelectTargetParams _params;

        public PlayerSelectSingleTargetState(SelectTargetParams selectTargetParams)
        {
            _params = selectTargetParams;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(_params.CharacterAction.ActionGuid, out bool found);
            if (!found)
            {
                GameLogger.LogError(string.Format("PlayerSelectTargetParams::OnEnter - No action data for action with guid {0}", _params.CharacterAction.ActionGuid.ToString()));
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

            _hasInvalidTarget = false;

            if (!selectionHit.collider)
                return;

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_params.CharacterAction.ActionGuid);

            bool validTargetForSelection = false;
            InvalidActionOutput invalidOutput = new InvalidActionOutput();
            if(selectionHit.collider.TryGetComponent<PFCharacter>(out PFCharacter targetCharacter))
            {
                validTargetForSelection = ActionHelpers.IsCharacterValidActionTarget(_params.SourceCharacter, targetCharacter, _params.CharacterAction, in actionData, ActionHelperFlags.None, out invalidOutput);

                _hasInvalidTarget = !validTargetForSelection;

                int successPercentage = 0;
                if (validTargetForSelection)
                {
                    successPercentage = Mathf.RoundToInt(ActionHelpers.EstimateActionSuccessChance(in actionData, _params.SourceCharacter, targetCharacter) * 100.0f);
                }

                TargetSelectionDisplayParams displayParams = new TargetSelectionDisplayParams
                {
                    CurrentTarget = targetCharacter,
                    IsValidTarget = validTargetForSelection,
                    SuccessPercentage = successPercentage,
                    InvalidTargetReason = ActionHelpers.GetInvalidTargetReasonString(invalidOutput.Reason, invalidOutput.Inverse),
                    TotalActionCost = actionData.ActionCost
                };

                _displayTargets.Add(displayParams);
            }

            if (validTargetForSelection && _selectAction.WasPressedThisFrame())
            {
                if (_params.SourceCharacter.TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
                {
                    PFActionContext actionContext = new PFActionContext
                    {
                        Source = _params.SourceCharacter,
                        MainTarget = new PFTarget(targetCharacter)
                    };

                    ActionTaskParams taskParams = new ActionTaskParams
                    {
                        CharacterAction = _params.CharacterAction,
                        ActionContext = actionContext,
                    };

                    taskComponent.SetNewTask(new PerformActionTask(_params.SourceCharacter, taskParams));

                    SwitchToState(new PlayerWaitForActionState(_params.SourceCharacter));
                    return;
                }
            }
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.SelectTarget;
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }
    }
}
