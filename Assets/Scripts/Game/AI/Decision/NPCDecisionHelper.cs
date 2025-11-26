using Cysharp.Threading.Tasks;
using Library;
using PFGame.Character;
using PFGame.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.AI
{
    public class NPCDecisionHelper
    {
        PFNPC _source;
        List<PFCharacter> _possibleTargets;

        Guid _bestAction;

        public NPCDecisionHelper(PFNPC source, List<PFCharacter> possibleTargets)
        {
            _source = source;
            _possibleTargets = possibleTargets;

            _bestAction = Guid.NewGuid();
        }

        public async UniTask CalculateBestAction()
        {
            float highestScore = float.MinValue;
            foreach(PFCharacter target in _possibleTargets)
            {
                foreach(Guid guid in _source.GetAvailableActions())
                {
                    if (!GuidManagerMap.ActionManager.TryGetGuidObject(guid, out ActionData actionData))
                        continue;

                    float newActionScore = ScoreActionForTarget(target, actionData);
                    if(newActionScore > highestScore)
                    {
                        _bestAction = guid;
                        highestScore = newActionScore;
                    }
                }

                await UniTask.NextFrame();
            }
        }

        public float ScoreActionForTarget(PFCharacter target, in ActionData actionData)
        {
            return 0.0f;
        }
    }
}
