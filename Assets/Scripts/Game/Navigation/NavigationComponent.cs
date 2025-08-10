using NUnit.Framework;
using Pathfinding;
using PFGame.Serialization;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
    [RequireComponent(typeof(FollowerEntity))]
    public class NavigationComponent : MonoBehaviour, IDynamicallyLoadedCharacter
    {
        FollowerEntity _followerEntity;
        List<SingleNodeBlocker> _nodeBlockers = new List<SingleNodeBlocker>();
        ITraversalProvider _traversalProvider;

        void Awake()
        {
            _followerEntity = GetComponent<FollowerEntity>();
        }

        public void OnFinishedLoad()
        {
            GameNavigationManager navigationManager = GameManagerMap.GetManager<GameNavigationManager>();
            Unity.Assertions.Assert.IsNotNull(navigationManager.GetBlockManager(), "NavigationComponent::OnFinishedLoad - Null block manager after managers loaded.");

            SingleNodeBlocker nodeBlocker = gameObject.AddComponent<SingleNodeBlocker>();
            nodeBlocker.manager = navigationManager.GetBlockManager();
            _nodeBlockers.Add(nodeBlocker);

            _traversalProvider = new BlockManager.TraversalProvider(navigationManager.GetBlockManager(), BlockManager.BlockMode.AllExceptSelector, _nodeBlockers);

            //_followerEntity.pathfindingSettings.traversalProvider = _traversalProvider;
        }

        public void SetNavDestination(Vector3 destination, bool blockDestination = true)
        {
            /*
            // TODO dcrowe - should probably make the blocking async!
            NodeBlocker blocker = GetMainNodeBlocker();
            blocker.UnblockAll();

            if(blockDestination)
            {
                blocker.Block(AstarPath.active.GetNearest(destination).node);

                const float radiusSearchModifier = 1250.0f;
                ConstantPath cpath = ConstantPath.Construct(destination, (int)(_followerEntity.radius * radiusSearchModifier), null);
                AstarPath.StartPath(cpath);

                cpath.BlockUntilCalculated();

                foreach(GraphNode node in cpath.allNodes)
                {
                    blocker.Block(node);
                }
            }
            */

            _followerEntity.SetDestination(destination);
        }

        public ITraversalProvider GetTraversalProvider()
        {
            return _traversalProvider;
        }

        public SingleNodeBlocker GetMainNodeBlocker()
        {
            return _nodeBlockers[0];
        }

        public FollowerEntity GetFollowerEntity()
        {
            return _followerEntity;
        }
    }
}
