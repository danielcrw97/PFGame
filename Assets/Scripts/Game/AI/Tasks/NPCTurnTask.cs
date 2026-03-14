using Cysharp.Threading.Tasks;
using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using System;
using System.Collections.Generic;

namespace PFGame.AI
{
    public class NPCTurnTask : BaseTask
    {
        PFNPC _npcCharacter;
        PFCombatComponent _combatComponent;

        NPCDecisionHelper _decisionHelper;

        const float _turnTimeout = 10.0f;

        bool _calculatingBestAction = false;

        public NPCTurnTask(PFCharacter character) : base(character)
        {
            Unity.Assertions.Assert.IsTrue(character is PFNPC, "NPCTurnTask added for non NPC");
            _npcCharacter = (PFNPC)character;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.NPCTaskTurn;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _decisionHelper = new NPCDecisionHelper(_npcCharacter);
            _combatComponent = _npcCharacter.GetComponent<PFCombatComponent>();

            _decisionHelper.CalculateBestAction().Forget();
            _calculatingBestAction = true;
        }

        public override void OnExit()
        {
            base.OnExit();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.GetActiveCharacter() == _npcCharacter)
            {
                encounterManager.EndCurrentTurn();
            }
        }

        public override void Process()
        {
            base.Process();

            if(_decisionHelper.HasFinished() && _calculatingBestAction)
            {
                _calculatingBestAction = false;

                NPCDecisionOutput decisionOutput = _decisionHelper.GetDecisionOutput();
                CharacterAction bestAction = decisionOutput.BestAction;
                Guid bestActionGuid = bestAction.ActionGuid;

                if(bestActionGuid != Guid.Empty)
                {
                    PFActionContext actionContext = new PFActionContext
                    {
                        Source = _npcCharacter,
                        MainTarget = decisionOutput.BestTarget,
                        CalculatedPath = decisionOutput.ActionPath,
                    };

                    if (decisionOutput.ActionPath != null && decisionOutput.BestAction.ActionGuid != PFConstants.s_StrideGuid)
                    {
                        // Perform two actions, striding first to a already calculated position
                        // TODO not sure about allocating here - fine for now
                        List<CharacterAction> actionsToPerform = new List<CharacterAction>(2);
                        actionsToPerform.Add(new CharacterAction(PFConstants.s_StrideGuid));
                        actionsToPerform.Add(decisionOutput.BestAction);

                        SetChildState(new PerformMultiActionTask(_npcCharacter, new MultiActionTaskParams
                        {
                            ActionContext = actionContext,
                            ActionsToPerform = actionsToPerform,
                            TotalActionCost = decisionOutput.ActionCost
                        }));
                    }
                    else
                    {
                        SetChildState(new PerformActionTask(_npcCharacter, new ActionTaskParams
                        {
                            CharacterAction = bestAction,
                            ActionContext = actionContext,
                            ActionCostOverride = decisionOutput.ActionCost
                        }));
                    }
                }
                else
                {

                }
            }

            if(_childState == null && !_calculatingBestAction)
            {
                if(_combatComponent.GetRemainingActions() == 0)
                {
                    SwitchToState(new IdleTask(GetCharacter()));
                    return;
                }

                _decisionHelper.CalculateBestAction().Forget();
                _calculatingBestAction = true;
            }

            if(_timeInState >= _turnTimeout)
            {
                SwitchToState(new IdleTask(GetCharacter()));
                return;
            }
        }
    }

}