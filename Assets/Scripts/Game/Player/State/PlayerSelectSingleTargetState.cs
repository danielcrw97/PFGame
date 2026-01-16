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

        public PlayerSelectSingleTargetState(SelectTargetParams selectTargetParams) : base(selectTargetParams.SourceCharacter, selectTargetParams.CharacterAction)
        {
            _params = selectTargetParams;
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.SelectSingleTarget;
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }

        protected override void OnSelectValidTarget(PFTarget target)
        {
            PFActionContext actionContext = new PFActionContext
            {
                Source = _params.SourceCharacter,
                MainTarget = target
            };

            ActionTaskParams taskParams = new ActionTaskParams
            {
                CharacterAction = _params.CharacterAction,
                ActionContext = actionContext,
            };

            _taskComp.SetNewTask(new PerformActionTask(_params.SourceCharacter, taskParams));

            SwitchToState(new PlayerWaitForActionState(_params.SourceCharacter));
            return;
        }
    }
}
