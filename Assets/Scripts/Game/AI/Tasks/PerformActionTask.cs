using Cysharp.Threading.Tasks;
using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.AI
{
    public struct ActionTaskParams
    {
        public Guid ActionGuid;
        public PFActionContext ActionContext;
        public byte ActionCostOverride;
        public bool MakeActionFree;
    }

    public class PerformActionTask : BaseTask
    {
        ActionTaskParams _taskParams;
        ActionData _actionData;

        PFCombatComponent _combatComponent;

        List<BaseTask> _baseTaskQueue = new List<BaseTask>();

        const float _actionTimeout = 10.0f;

        public PerformActionTask(PFCharacter character, ActionTaskParams taskParams) : base(character)
        {
            _taskParams = taskParams;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.PerformAction;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if(!GuidManagerMap.ActionManager.TryGetGuidObject(_taskParams.ActionGuid, out _actionData))
            {
                Debug.LogError(string.Format("PerformActionTask::OnEnter - Action data not found for guid {0}", _taskParams.ActionGuid.ToString()));
                QuitState();
                return;
            }

            if(GetCharacter().TryGetComponent<PFCombatComponent>(out _combatComponent))
            {
                if(!_taskParams.MakeActionFree)
                {
                    byte actionCost = CalculateActionCost();
                    _combatComponent.SpendActions(actionCost);
                }

                _combatComponent.OnStartAction(_actionData);
            }         

            // Run behaviours
            if(_actionData.Behaviours != null && _actionData.Behaviours.Count > 0)
            {
                SetupTaskQueue(_actionData.Behaviours);
                if(_baseTaskQueue.Count == 0)
                {
                    QuitState();
                    return;
                }
            }
            else
            {
                // TODO Have some effects on action data that can be immediately applied? E.g. play FX with no animation? 
                QuitState();
                return;
            }
        }

        public override void Process()
        {
            base.Process();

            if(_timeInState >= _actionTimeout)
            {
                QuitState();
                return;
            }

            // Once async action task is done, finish
            if (_baseTaskQueue.Count > 0 || _childState != null)
            {
                if (_childState == null)
                {
                    BaseTask newChildTask = _baseTaskQueue[_baseTaskQueue.Count - 1];
                    SetChildState(newChildTask);
                    _baseTaskQueue.RemoveAt(_baseTaskQueue.Count - 1);
                }
            }
            else
            {
                // Work is done - quit the state
                QuitState();
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            if(_combatComponent)
            {
                if (_actionData.Traits.HasFlag(ActionTraits.Attack))
                {
                    _combatComponent.AddToMAP(false);
                }

                _combatComponent.OnFinishedAction(_actionData);
            }
        }

        void SetupTaskQueue(List<PFBehaviour> behaviours)
        {
            for(int i = behaviours.Count - 1; i >= 0; --i)
            {
                PFBehaviour behaviour = behaviours[i];
                BaseTask taskToQueue = behaviour.CreateTaskFromBehaviour(_taskParams.ActionContext, _taskParams.ActionGuid);
                if(taskToQueue != null)
                {
                    _baseTaskQueue.Add(taskToQueue);
                }
            }
        }

        byte CalculateActionCost()
        {
            if (_taskParams.ActionCostOverride != 0)
                return _taskParams.ActionCostOverride;

            return _actionData.ActionCost;
        }
    }
}
