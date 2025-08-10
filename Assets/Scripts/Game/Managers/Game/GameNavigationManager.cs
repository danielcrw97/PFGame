using Cysharp.Threading.Tasks;
using Pathfinding;
using UnityEditor;
using UnityEngine;

namespace PFGame
{
    public class GameNavigationManager : BaseGameManager
    {
        BlockManager _blockManager;

        public async override UniTask OnLoadLevel(LevelData levelData)
        {
            GameObject blockManagerGO = new GameObject("BlockManager");
            _blockManager = blockManagerGO.AddComponent<BlockManager>();

            await UniTask.CompletedTask;
        }

        public override void OnUnloadLevel()
        {
            base.OnUnloadLevel();

            GameObject.Destroy(_blockManager.gameObject);
        }

        public BlockManager GetBlockManager()
        {
            return _blockManager;
        }
    }
}
