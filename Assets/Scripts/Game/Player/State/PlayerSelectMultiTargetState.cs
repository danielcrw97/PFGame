using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Player;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Game.Player.State
{
    public struct SelectMultiTargetParams
    {
        public PFCharacter SourceCharacter;
        public CharacterAction CharacterAction;
        public int MaxNumTargets;
    }

    public class PlayerSelectMultiTargetState : PlayerTargetSelectionState
    {
        InputAction _selectAction;
        InputAction _backAction;

        SelectMultiTargetParams _params;

        List<PFTarget> _currentTargets;

        public PlayerSelectMultiTargetState(SelectMultiTargetParams multiTargetParams) : base(multiTargetParams.SourceCharacter, multiTargetParams.CharacterAction)
        {
            _params = multiTargetParams;
            _currentTargets = new List<PFTarget>(multiTargetParams.MaxNumTargets);
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.SelectMultiTarget;
        }

        protected override void OnSelectValidTarget(PFTarget target)
        {
            if (!target.CharacterTarget)
                return;

            // Remove an already selected target
            if(!_selectFlags.HasFlag(SelectionFlags.AllowDuplicates))
            {
                for(int i = 0; i < _currentTargets.Count; ++i)
                {
                    PFTarget existingTarget = _currentTargets[i];
                    if(existingTarget.CharacterTarget == target.CharacterTarget)
                    {
                        _currentTargets.RemoveAt(i);
                        return;
                    }
                }
            }

            _currentTargets.Add(target);

            if(_currentTargets.Count >= _params.MaxNumTargets)
            {
                ActionTaskParams taskParams = new ActionTaskParams
                {
                    CharacterAction = _params.CharacterAction,
                    ActionContext = new PFActionContext
                    {
                        Source = _params.SourceCharacter,
                        MainTarget = _currentTargets[0],
                        AllTargets = _currentTargets
                    },
                };

                _taskComp.SetNewTask(new PerformActionTask(_params.SourceCharacter, taskParams));

                SwitchToState(new PlayerWaitForActionState(_params.SourceCharacter));
                return;
            }
        }
    }
}
