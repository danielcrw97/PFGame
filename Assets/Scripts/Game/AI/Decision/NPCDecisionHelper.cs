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
        public CharacterAction BestAction;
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

            _decisionOutput.BestAction = new CharacterAction(Guid.Empty);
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

            foreach (CharacterAction charAction in _source.GetAvailableActions())
            {
                Guid guid = charAction.ActionGuid;
                if (guid == Guid.Empty)
                    continue;

                GuidManagerMap.ActionManager.TryGetGuidObject(guid, out bool found);
                if (!found)
                    continue;

                if (!CanUseAction(charAction))
                    continue;

                CalculateValidTargetsForAction(charAction);

                byte baseActionCost = GetBaseActionCost(guid);

                foreach (PFTarget target in _actionTargets)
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
                        totalActionCost += NavigationHelpers.ConvertPathLengthToActionCost(navPath, navPath.GetTotalLength(), _source.GetCurrentSpeed());
                    }

                    if (totalActionCost > _actionsRemaining)
                        continue;

                    float newActionScore = ScoreActionForTarget(target, navPath, totalActionCost, guid);
                    if (newActionScore > highestScore)
                    {
                        _decisionOutput = new NPCDecisionOutput
                        {
                            BestAction = charAction,
                            BestTarget = target,
                            ActionCost = totalActionCost,
                            ActionPath = navPath
                        };

                        highestScore = newActionScore;
                    }
                }

                await UniTask.NextFrame();
            }

            // Backup to just moving to the nearest enemy
            if(_decisionOutput.BestAction.ActionGuid == Guid.Empty)
            {
                GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
                PFCharacter closestEnemy = encounterManager.GetNearestEnemy(_source);
                if(closestEnemy != null)
                {
                    ABPath nearestPath = _navComponent.CalculateNearestPathToPosition(closestEnemy.transform.position);
                    
                    _decisionOutput = new NPCDecisionOutput
                    {
                        BestAction = new CharacterAction(PFConstants.s_StrideGuid),
                        BestTarget = nearestPath != null ? new PFTarget((Vector3)nearestPath.EndNode.position) : new PFTarget(closestEnemy.transform.position),
                        ActionCost = _source.CombatComponent.GetRemainingActions(),
                        ActionPath = nearestPath
                    };
                }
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

        void CalculateValidTargetsForAction(CharacterAction charAction)
        {
            _actionTargets.Clear();

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(charAction.ActionGuid, out bool found);
            if (!found)
                return;

            switch (actionData.SelectionType)
            {
                case SelectionType.SingleTarget:
                    CalculateValidTargets_SingleTarget(charAction, actionData);
                    return;

                case SelectionType.Self:
                    _actionTargets.Add(new PFTarget(_source));
                    return;

                default:
                    Unity.Assertions.Assert.IsTrue(false, string.Format("NPCDecisionHelper::CalculateValidTargetsForAction - Selection type {0} not handled", actionData.SelectionType.ToString()));
                    return;
            }
        }

        void CalculateValidTargets_SingleTarget(CharacterAction action, in ActionData actionData)
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            List<EncounterParticipant> participants = encounterManager.GetParticipants();

            foreach(var encounterParticipant in participants)
            {
                if (!encounterParticipant.Character)
                    continue;

                // Check if we can actually use this action on the target - ignoring the range as we will check if we can move into range
                ActionHelperFlags helperFlags = ActionHelperFlags.IgnoreRange | ActionHelperFlags.IgnoreLoS;
                if (!ActionHelpers.IsCharacterValidTargetForNPCDecisionAction(_source, encounterParticipant.Character, action, in actionData, helperFlags))
                    continue;

                _actionTargets.Add(new PFTarget(encounterParticipant.Character));
            }
        }

        bool CanUseAction(CharacterAction charAction)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(charAction.ActionGuid);
            return ActionHelpers.CanCharacterUseAction(_source, charAction, in actionData);
        }
        byte GetBaseActionCost(Guid actionGuid)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(actionGuid);
            return actionData.ActionCost;
        }

        int GetActionRange(PFExpressionContext context, Guid actionGuid)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(actionGuid);
            return ActionHelpers.GetRangeForAction(_source, in actionData);
        }
    }
}
