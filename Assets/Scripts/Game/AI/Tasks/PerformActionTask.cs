using Cysharp.Threading.Tasks;
using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.AI
{
    public struct ActionTaskParams
    {
        public CharacterAction CharacterAction;
        public PFActionContext ActionContext;
        public byte ActionCostOverride;
        public bool MakeActionFree;
    }

    public class PerformActionTask : BaseTask
    {
        ActionTaskParams _taskParams;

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

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(_taskParams.CharacterAction.ActionGuid, out bool sucesss);
            if(!sucesss)
            {
                GameLogger.LogError(string.Format("PerformActionTask::OnEnter - Action data not found for guid {0}", _taskParams.CharacterAction.ToString()));
                QuitState();
                return;
            }

            if (_taskParams.ActionContext.CalculatedPath != null)
                _taskParams.ActionContext.CalculatedPath.Claim(this);

            if(GetCharacter().TryGetComponent<PFCombatComponent>(out _combatComponent))
            {
                if(!_taskParams.MakeActionFree)
                {
                    byte actionCost = CalculateActionCost(in actionData);
                    _combatComponent.SpendActions(actionCost);
                }

                _combatComponent.OnStartAction(actionData);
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

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_taskParams.CharacterAction.ActionGuid);

            if (_taskParams.ActionContext.CalculatedPath != null)
                _taskParams.ActionContext.CalculatedPath.Release(this);

            if (_combatComponent)
            {
                if (actionData.Traits.HasFlag(ActionTraits.Attack))
                {
                    _combatComponent.AddToMAP(false);
                }

                _combatComponent.OnFinishedAction(actionData);
            }

            if(_taskParams.CharacterAction.SpellbookSource != null)
            {
                ref readonly SpellData spellData = ref GuidManagerMap.SpellManager.TryGetGuidObject(_taskParams.CharacterAction.SpellGuid, out bool success);
                if(success)
                {
                    _taskParams.CharacterAction.SpellbookSource.OnCastSpell(new Spell.KnownSpell
                    {
                        SpellGuid = new GuidObjectRef<SpellSO>(_taskParams.CharacterAction.SpellGuid),
                        Level = spellData.BaseLevel
                    });
                }
            }
        }

        void SetupTaskQueue(List<PFBehaviour> behaviours)
        {
            for(int i = behaviours.Count - 1; i >= 0; --i)
            {
                PFBehaviour behaviour = behaviours[i];
                BaseTask taskToQueue = behaviour.CreateTaskFromBehaviour(_taskParams.ActionContext, _taskParams.CharacterAction.ActionGuid);
                if(taskToQueue != null)
                {
                    _baseTaskQueue.Add(taskToQueue);
                }
            }
        }

        byte CalculateActionCost(in ActionData actionData)
        {
            if (_taskParams.ActionCostOverride != 0)
                return _taskParams.ActionCostOverride;

            return actionData.ActionCost;
        }
    }
}
