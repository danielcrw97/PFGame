using Cysharp.Threading.Tasks;
using Library;
using PFGame.Character;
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

        public NPCDecisionHelper(PFNPC source, List<PFCharacter> possibleTargets)
        {
            _source = source;
            _possibleTargets = possibleTargets;
        }

        public UniTask CalculateBestAction()
        {
            return UniTask.CompletedTask;
        }
    }
}
