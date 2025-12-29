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

    public class PlayerSelectTargetState : PlayerState
    {
        InputAction _selectAction;
        InputAction _backAction;

        SelectTargetParams _params;

        int _displayedActionCost;

        public PlayerSelectTargetState(SelectTargetParams selectTargetParams)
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

            _displayedActionCost = actionData.ActionCost;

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

        bool IsTargetValid(PFCharacter targetCharacter)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_params.CharacterAction.ActionGuid);

            return ActionHelpers.IsCharacterValidActionTarget(_params.SourceCharacter, targetCharacter, _params.CharacterAction.ActionGuid, in actionData, ActionHelperFlags.None);
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }

        public override int GetDisplayedActionCost()
        {
            return _displayedActionCost;
        }
    }
}
