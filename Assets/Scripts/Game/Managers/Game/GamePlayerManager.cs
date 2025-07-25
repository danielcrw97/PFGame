using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PFGame.Player
{
    public class GamePlayerManager : BaseGameManager
    {
        public override void Init()
        {
            base.Init();
        }

        public override UniTask OnLoadLevel(LevelData levelData)
        {
            return UniTask.CompletedTask;
        }
    }
}
