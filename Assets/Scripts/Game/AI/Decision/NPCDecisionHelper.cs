using Cysharp.Threading.Tasks;
using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Navigation;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.AI
{
    public class NPCDecisionHelper
    {
        PFNPC _source;
        PFCombatComponent _combatComponent;

        byte _actionsRemaining;

        List<PFTarget> _actionTargets = new List<PFTarget>();

        Guid _bestAction;
        PFTarget _bestTarget;
        byte _actionCost;
        bool _finishedCalculation;

        public NPCDecisionHelper(PFNPC source)
        {
            _source = source;

            Reset();
        }

        public void Reset()
        {
            if (_source.TryGetComponent<PFCombatComponent>(out _combatComponent))
            {
                _actionsRemaining = _combatComponent.GetRemainingActions();
            }

            _bestAction = Guid.Empty;
            _bestTarget.Reset();
            _actionCost = 0;
            _finishedCalculation = false;

        }

        public bool HasFinished()
        {
            return _finishedCalculation;
        }

        public byte GetActionCost()
        {
            return _actionCost;
        }

        public async UniTaskVoid CalculateBestAction()
        {
            Reset();

            float highestScore = float.MinValue;

            foreach (Guid guid in _source.GetAvailableActions())
            {
                ActionData actionData;
                if (!GuidManagerMap.ActionManager.TryGetGuidObject(guid, out actionData))
                    continue;

                byte baseActionCost = actionData.ActionCost;
                if (baseActionCost > _actionsRemaining)
                    continue;

                CalculateValidTargetsForAction(actionData);

                foreach(PFTarget target in _actionTargets)
                {
                    float newActionScore = ScoreActionForTarget(target, actionData);
                    if (newActionScore > highestScore)
                    {
                        _bestAction = guid;
                        _bestTarget = target;
                        _actionCost = baseActionCost;
                        highestScore = newActionScore;
                    }
                }

                await UniTask.NextFrame();
            }

            _finishedCalculation = true;
        }

        public Guid GetBestAction()
        {
            return _bestAction;
        }

        public PFTarget GetBestTarget()
        {
            return _bestTarget;
        }

        public float ScoreActionForTarget(PFTarget target, in ActionData actionData)
        {
            PFExpressionContext expressionContext = new PFExpressionContext
            {
                Character = _source
            };

            const float rangeOffset = 0.05f;
            int range = actionData.RangeExpression != null ? actionData.RangeExpression.Evaluate(expressionContext) : actionData.RangeConstant;
            float worldRange = NavigationHelpers.ConvertPFDistanceToWorldDistance(range) + rangeOffset;

            Vector3 targetPosition = target.GetPosition();

            byte actionCost = actionData.ActionCost;

            float sqrDistToTarget = (targetPosition - _source.transform.position).sqrMagnitude;
            if(sqrDistToTarget > (worldRange * worldRange))
            {
                // Add to action cost for moving there
            }

            return 5.0f;
        }

        ActionScoreParams ConstructActionScoreParams()
        {
            ActionScoreParams actionScoreParams = new ActionScoreParams();
            return actionScoreParams;
        }

        void CalculateValidTargetsForAction(in ActionData actionData)
        {
            _actionTargets.Clear();

            switch(actionData.SelectionType)
            {
                case SelectionType.SingleTarget:
                    CalculateValidTargets_SingleTarget(actionData);
                    return;

                default:
                    Unity.Assertions.Assert.IsTrue(false, string.Format("NPCDecisionHelper::CalculateValidTargetsForAction - Selection type {0} not handled", actionData.SelectionType.ToString()));
                    return;
            }
        }

        void CalculateValidTargets_SingleTarget(in ActionData actionData)
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            List<EncounterParticipant> participants = encounterManager.GetParticipants();

            foreach(var encounterParticipant in participants)
            {
                PFCharacter potentialCharacter = encounterParticipant.Character;
                if (!potentialCharacter)
                    continue;

                PFConditionContext conditionContext = new PFConditionContext
                {
                    Source = _source,
                    Target = potentialCharacter,
                };

                if (actionData.TargetCondition != null && !actionData.TargetCondition.Evaluate(conditionContext))
                    continue;

                _actionTargets.Add(new PFTarget(potentialCharacter));
            }
        }
    }
}
