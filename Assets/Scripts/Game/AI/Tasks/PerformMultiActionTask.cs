using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using System;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;

namespace PFGame.AI
{
    public struct MultiActionTaskParams
    {
        public PFActionContext ActionContext;
        public List<CharacterAction> ActionsToPerform;
        public byte TotalActionCost;
    }

    public class PerformMultiActionTask : BaseTask
    {
        MultiActionTaskParams _taskParams;

        PFCombatComponent _combatComponent;

        public PerformMultiActionTask(PFCharacter character, MultiActionTaskParams taskParams)
            : base(character)
        {
            _taskParams = taskParams;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.PerformMultiAction;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if (GetCharacter().TryGetComponent<PFCombatComponent>(out _combatComponent))
            {
                byte actionCost = _taskParams.TotalActionCost;
                _combatComponent.SpendActions(actionCost);
            }
        }

        public override void Process()
        {
            base.Process();

            if (_taskParams.ActionsToPerform.Count > 0 || _childState != null)
            {
                if (_childState == null)
                {
                    CharacterAction nextAction = _taskParams.ActionsToPerform[0];

                    ActionTaskParams actionTaskParams = new ActionTaskParams
                    {
                        CharacterAction = nextAction,
                        ActionContext = _taskParams.ActionContext,
                        MakeActionFree = true
                    };

                    PerformActionTask performActionTask = new PerformActionTask(GetCharacter(), actionTaskParams);
                    SetChildState(performActionTask);

                    _taskParams.ActionsToPerform.RemoveAt(0);
                }
            }
            else
            {
                QuitState();
                return;
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
