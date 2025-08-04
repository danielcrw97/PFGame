using Cysharp.Threading.Tasks;
using NUnit.Framework;
using PFGame.Character;
using PFGame.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.AI
{
    public struct ActionTaskParams
    {
        public PFActionContext ActionContext;
        public Guid ActionGuid;
    }

    public class PerformActionTask : BaseTask
    {
        ActionTaskParams _taskParams;

        UniTask _actionUniTask;

        List<BaseTask> _baseTaskQueue = new List<BaseTask>();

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

            if(!GuidManagerMap.ActionManager.TryGetGuidObject(_taskParams.ActionGuid, out ActionData actionData))
            {
                Debug.LogError(string.Format("PerformActionTask::OnEnter - Action data not found for guid {0}", _taskParams.ActionGuid.ToString()));
                QuitState();
                return;
            }

            // Run behaviours
            if(actionData.Behaviours != null && actionData.Behaviours.Count > 0)
            {
                SetupTaskQueue(actionData.Behaviours);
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
        }

        void SetupTaskQueue(List<PFBehaviour> behaviours)
        {
            for(int i = behaviours.Count - 1; i >= 0; --i)
            {
                PFBehaviour behaviour = behaviours[i];
                BaseTask taskToQueue = behaviour.CreateTaskFromBehaviour(_taskParams.ActionContext);
                if(taskToQueue != null)
                {
                    _baseTaskQueue.Add(taskToQueue);
                }
            }
        }
    }
}
