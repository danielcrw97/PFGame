using Cysharp.Threading.Tasks;
using Pathfinding;
using Pathfinding.Pooling;
using UnityEditor;
using UnityEngine;

namespace PFGame
{
    public class GameNavigationManager : BaseGameManager
    {
        BlockManager _blockManager;

        static readonly int _abPathPoolSize = 16;

        public override void Init()
        {
            base.Init();

            // TODO Init ABPath pool for use
            /*
            for(int i = 0; i < _abPathPoolSize; ++i)
            {
                ABPath abPath = ABPath.Construct(Vector3.zero, Vector3.zero);
                abPath.Claim(this);
                abPath.Release(this);
            }
            */
        }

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

        public bool IsNodeBlockedByAnyAgent(GraphNode node)
        {
            return _blockManager.IsNodeBlocked(node);
        }
    }
}
