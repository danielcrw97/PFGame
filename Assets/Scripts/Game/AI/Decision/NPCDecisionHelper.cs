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
    public struct NPCDecisionOutput
    {
        public Guid BestAction;
        public PFTarget BestTarget;
        public byte ActionCost;
        public ABPath ActionPath;
    }

    public class NPCDecisionHelper
    {
        PFNPC _source;
        PFCombatComponent _combatComponent;
        NavigationComponent _navComponent;

        byte _actionsRemaining;

        List<PFTarget> _actionTargets = new List<PFTarget>();

        NPCDecisionOutput _decisionOutput;
        bool _finishedCalculation = false;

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

            _source.TryGetComponent<NavigationComponent>(out _navComponent);

            _decisionOutput.BestAction = Guid.Empty;
            _decisionOutput.BestTarget.Reset();
            _decisionOutput.ActionCost = 0;
            _decisionOutput.ActionPath = null;

            _finishedCalculation = false;

        }

        public bool HasFinished()
        {
            return _finishedCalculation;
        }

        public async UniTaskVoid CalculateBestAction()
        {
            Reset();

            float highestScore = float.MinValue;

            GraphNode nearestNode = AstarPath.active.GetNearest(_source.transform.position).node;

            foreach (Guid guid in _source.GetAvailableActions())
            {
                GuidManagerMap.ActionManager.TryGetGuidObject(guid, out bool found);
                if (!found)
                    continue;

                byte baseActionCost = GetBaseActionCost(guid);
                if (baseActionCost > _actionsRemaining)
                    continue;

                CalculateValidTargetsForAction(guid);

                foreach(PFTarget target in _actionTargets)
                {
                    PFExpressionContext expressionContext = new PFExpressionContext
                    {
                        Character = _source
                    };

                    int range = GetActionRange(expressionContext, guid);
                    
                    float worldRange = NavigationHelpers.ConvertPFDistanceToRangeDistance(range);

                    byte totalActionCost = baseActionCost;

                    ABPath navPath = _navComponent.CalculatePathWithinRangeAndLoS(target.GetPosition(), range);
                    if(navPath.endNode == nearestNode)
                    {
                        navPath = null;
                    }
                    else
                    {
                        totalActionCost += NavigationHelpers.ConvertPathLengthToActionCost(navPath.GetTotalLength(), _source.GetCurrentSpeed());
                    }

                    if (totalActionCost > _actionsRemaining)
                        continue;

                    float newActionScore = ScoreActionForTarget(target, navPath, totalActionCost, guid);
                    if (newActionScore > highestScore)
                    {
                        _decisionOutput = new NPCDecisionOutput
                        {
                            BestAction = guid,
                            BestTarget = target,
                            ActionCost = totalActionCost,
                            ActionPath = navPath
                        };

                        highestScore = newActionScore;
                    }
                }

                await UniTask.NextFrame();
            }

            _finishedCalculation = true;
        }

        public NPCDecisionOutput GetDecisionOutput()
        {
            return _decisionOutput;
        }

        public float ScoreActionForTarget(PFTarget target, ABPath path, byte totalCost, Guid actionGuid)
        {
            ActionScoreParams actionScoreParams = new ActionScoreParams();
            actionScoreParams.Source = _source;
            actionScoreParams.Target = target;
            actionScoreParams.PathForAction = path;
            actionScoreParams.TotalCost = totalCost;

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(actionGuid);
            return actionData.ActionScorer ? actionData.ActionScorer.ScoreActionForTarget(actionScoreParams) : 0.0f;
        }

        void CalculateValidTargetsForAction(Guid actionGuid)
        {
            _actionTargets.Clear();

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(actionGuid, out bool found);
            if (!found)
                return;

            switch (actionData.SelectionType)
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

                EffectContext conditionContext = new EffectContext
                {
                    Source = _source,
                    Target = new PFTarget(potentialCharacter),
                };

                if (actionData.TargetCondition != null && !actionData.TargetCondition.Evaluate(conditionContext))
                    continue;

                _actionTargets.Add(new PFTarget(potentialCharacter));
            }
        }

        byte GetBaseActionCost(Guid actionGuid)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(actionGuid);
            return actionData.ActionCost;
        }

        int GetActionRange(PFExpressionContext context, Guid actionGuid)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(actionGuid);
            return actionData.RangeExpression != null ? actionData.RangeExpression.Evaluate(context) : actionData.RangeConstant;
        }
    }
}
