using Drawing;
using HighlightPlus;
using NUnit.Framework;
using Pathfinding;
using PFGame.Combat;
using PFGame.Navigation;
using PFGame.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Unity.Mathematics;
using UnityEngine;

namespace PFGame.Character
{
    [RequireComponent(typeof(FollowerEntity), typeof(Seeker))]
    public class NavigationComponent : MonoBehaviour, ICharacterComponent, IDynamicallyLoadedCharacter
    {
        public event Action FinishedGridMovementEvent;

        // Generalised movement components
        FollowerEntity _followerEntity;

        // Grid movement components
        Seeker _gridSeeker;
        AIPath _gridPath;

        ConstantPath _reachableNodesPath;
        HashSet<uint> _reachableNodes = new HashSet<uint>();
        GameObject _visualReachableArea;

        bool _snappedToGrid = false;
        bool _calculatingReachableNodes = false;

        List<SingleNodeBlocker> _nodeBlockers = new List<SingleNodeBlocker>();
        ITraversalProvider _traversalProvider;

        PFCharacter _characterComp;
        PFCombatComponent _combatComp;

        void Awake()
        {
            _followerEntity = GetComponent<FollowerEntity>();
            _gridSeeker = GetComponent<Seeker>();
            _characterComp = GetComponent<PFCharacter>();
            _gridPath = GetComponent<AIPath>();

            if (!_visualReachableArea)
            {
                _visualReachableArea = new GameObject("VisualReachableArea");
                _visualReachableArea.AddComponent<MeshFilter>();
                _visualReachableArea.AddComponent<MeshRenderer>();
                _visualReachableArea.AddComponent<HighlightEffect>();
            }

            _combatComp = GetComponent<PFCombatComponent>();
            if (_combatComp)
            {
                _combatComp.AddedToEncounterEvent += OnEnterEncounter;
                _combatComp.RemovedFromEncounterEvent += OnExitEncounter;
                _combatComp.TurnStartEvent += OnStartTurn;
                _combatComp.FinishedActionEvent += OnFinishedAction;
            }
        }

        void OnDestroy()
        {
            PFCombatComponent combatComp = GetComponent<PFCombatComponent>();
            if (combatComp)
            {
                combatComp.AddedToEncounterEvent -= OnEnterEncounter;
                combatComp.RemovedFromEncounterEvent -= OnExitEncounter;
                combatComp.TurnStartEvent -= OnStartTurn;
                combatComp.FinishedActionEvent -= OnFinishedAction;
            }
        }

        public void Process()
        {
            if(_reachableNodesPath != null && !_calculatingReachableNodes && _characterComp is PFHero)
            {
                foreach(GraphNode node in _reachableNodesPath.allNodes)
                {
                    float nodeSize = AstarPath.active.data.gridGraph.nodeSize;
                    Draw.WirePlane((float3)node.position, Vector3.up, new float2(nodeSize, nodeSize));
                }
            }
        }

        public void UpdateRotationTowards(Vector3 direction)
        {
            if(_snappedToGrid)
            {
                float rotationSpeed  = _gridPath.rotationSpeed * UnityEngine.Time.deltaTime;
                _gridPath.rotation = _gridPath.SimulateRotationTowards(direction, rotationSpeed);
            }
            else
            {
                _followerEntity.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }
        }

        public void OnFinishedLoad()
        {
            GameNavigationManager navigationManager = GameManagerMap.GetManager<GameNavigationManager>();
            Unity.Assertions.Assert.IsNotNull(navigationManager.GetBlockManager(), "NavigationComponent::OnFinishedLoad - Null block manager after managers loaded.");

            SingleNodeBlocker nodeBlocker = gameObject.AddComponent<SingleNodeBlocker>();
            nodeBlocker.manager = navigationManager.GetBlockManager();
            _nodeBlockers.Add(nodeBlocker);

            _traversalProvider = new BlockManager.TraversalProvider(navigationManager.GetBlockManager(), BlockManager.BlockMode.AllExceptSelector, _nodeBlockers);
            _gridSeeker.traversalProvider = _traversalProvider;

            nodeBlocker.BlockAtCurrentPosition();
        }

        public void OnFinishGridMovement()
        {
            if (!_snappedToGrid)
                return;

            SingleNodeBlocker blocker = GetMainNodeBlocker();
            if (blocker)
            {
                blocker.BlockAtCurrentPosition();
            }

            CalculateReachableNodes();

            FinishedGridMovementEvent.Invoke();
        }

        public void SetNavDestination(Vector3 destination, bool blockDestination = true)
        {
            if(_snappedToGrid)
            {
                GraphNode destNode = AstarPath.active.GetNearest(destination).node;
                _gridSeeker.StartPath(transform.position, destination, OnFoundGridPath);
            }
            else
            {
                _followerEntity.SetDestination(destination);
            }
        }

        public void SetNavPath(Pathfinding.Path path)
        {
            if(_snappedToGrid)
            {
                _gridPath.SetPath(path);
            }
            else
            {
                _followerEntity.SetPath(path);
            }

        }

        public bool HasReachedDestination()
        {
            if(_snappedToGrid)
            {
                return _gridPath.reachedDestination || !_gridPath.hasPath;
            }
            else
            {
                return _followerEntity.reachedDestination || !_followerEntity.hasPath;
            }
        }

        public void CalculatePathToDestination(Vector3 destination, Pathfinding.OnPathDelegate OnFindPath)
        {
            if(_snappedToGrid)
            {
                _gridSeeker.StartPath(transform.position, destination, OnFindPath);
            }
            else
            {
                ABPath.Construct(_followerEntity.position, destination, OnFindPath);
            }
        }

        public void SnapToCombatGrid(HashSet<uint> _blockedNodes)
        {
            AstarPath graph = AstarPath.active;
            Unity.Assertions.Assert.IsNotNull(graph);

            GraphNode currentNode = graph.GetNearest(transform.position).node;
            GraphNode desiredNode = null;

            Unity.Assertions.Assert.IsNotNull(currentNode, "NavigationComponent::SnapToCombatGrid - Could not find current node for character!");

            if(!_blockedNodes.Contains(currentNode.NodeIndex))
            {
                desiredNode = currentNode;
            }
            else
            {
                const int initialNodeSearchLength = 3;
                List<GraphNode> foundNodes = PathUtilities.BFS(currentNode, initialNodeSearchLength, -1);
                foundNodes.Sort((GraphNode a, GraphNode b) => (int)Mathf.Sign(Vector3.SqrMagnitude((Vector3)a.position - transform.position) - Vector3.SqrMagnitude((Vector3)b.position - transform.position)));

                foreach(GraphNode foundNode in foundNodes)
                {
                    if (_blockedNodes.Contains(foundNode.NodeIndex))
                        continue;

                    desiredNode = foundNode;
                    break;
                }

                if (desiredNode == null)
                {
                    const int extendedNodeSearchLength = 10;
                    foundNodes = PathUtilities.BFS(currentNode, extendedNodeSearchLength, -1, node => !_blockedNodes.Contains(node.NodeIndex));

                    // TODO - We should only really sort the initial ones, sorting the whole list is a not needed performance cost
                    foundNodes.Sort((GraphNode a, GraphNode b) => (int)Mathf.Sign(Vector3.SqrMagnitude((Vector3)a.position - transform.position) - Vector3.SqrMagnitude((Vector3)b.position - transform.position)));


                    foreach (GraphNode foundNode in foundNodes)
                    {
                        if (_blockedNodes.Contains(foundNode.NodeIndex))
                            continue;

                        desiredNode = foundNode;
                        break;
                    }
                }
            }

            if(desiredNode != null)
            {
                _blockedNodes.Add(desiredNode.NodeIndex);
                Vector3 desiredPos = (Vector3)currentNode.position;
                _followerEntity.Teleport(desiredPos);
            }
            else
            {
                Debug.LogError("NavigationComponent::SnapToCombatGrid - Could not find node to snap the character to! Need backup for this.");
            }

            _snappedToGrid = true;
        }

        public float GetCurrentSpeed()
        {
            return Mathf.Sqrt(Mathf.Max(_followerEntity.velocity.sqrMagnitude, _gridPath.velocity.sqrMagnitude));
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

        public void CalculateReachableNodes()
        {
            _reachableNodes.Clear();

            byte remainingActions = _combatComp.GetRemainingActions();
            if(remainingActions == 0)
            {
                _reachableNodesPath = null;
                return;
            }

            _calculatingReachableNodes = true;

            sbyte currentSpeed = _characterComp.GetCurrentSpeed();
            int reachableSpeed = NavigationHelpers.ConvertCurrentSpeedToNodeMovement(currentSpeed) * remainingActions;

            // TODO dcrowe - Stop allocating paths and instead use a pool
            if(_reachableNodesPath != null)
            {
                _reachableNodesPath.Release(this);
            }

            _reachableNodesPath = ConstantPath.Construct(transform.position, reachableSpeed, null);
            _gridSeeker.StartPath(_reachableNodesPath, OnCalculatedReachableNodes);

            _reachableNodesPath.Claim(this);
        }

        public bool CanReachNode(GraphNode node)
        {
            return _reachableNodes.Contains(node.NodeIndex);
        }

        void RebuildReachableVisuals()
        {
            float nodeSize = AstarPath.active.data.gridGraph.nodeSize;

            MeshFilter filter = _visualReachableArea.GetComponent<MeshFilter>();
            MeshRenderer renderer = _visualReachableArea.GetComponent<MeshRenderer>();

            Mesh visualMesh = new Mesh();

            List<Vector3> meshVerts = new List<Vector3>();
            List<Vector3> meshNormals = new List<Vector3>();
            List<int> meshTriangles = new List<int>();

            foreach(GridNode node in _reachableNodesPath.allNodes)
            {
                Vector3 pos = (Vector3)node.position;
                float halfNodeSize = nodeSize / 2.0f;

                int startIndex = meshVerts.Count;

                meshVerts.Add(new Vector3(pos.x - halfNodeSize, pos.y, pos.z - halfNodeSize));
                meshVerts.Add(new Vector3(pos.x - halfNodeSize, pos.y, pos.z + halfNodeSize));
                meshVerts.Add(new Vector3(pos.x + halfNodeSize, pos.y, pos.z - halfNodeSize));
                meshVerts.Add(new Vector3(pos.x + halfNodeSize, pos.y, pos.z + halfNodeSize));

                meshTriangles.Add(startIndex);
                meshTriangles.Add(startIndex + 1);
                meshTriangles.Add(startIndex + 2);

                meshTriangles.Add(startIndex + 1);
                meshTriangles.Add(startIndex + 3);
                meshTriangles.Add(startIndex + 2);
            }

            visualMesh.SetVertices(meshVerts);
            visualMesh.SetTriangles(meshTriangles, 0);

            visualMesh.RecalculateNormals();
            visualMesh.RecalculateBounds();

            filter.mesh = visualMesh;
        }

        void OnEnterEncounter()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            SnapToCombatGrid(encounterManager.GetBlockedNodesForPlacement());

            _followerEntity.enabled = false;
            _gridPath.enabled = true;
        }

        void OnExitEncounter()
        {
            _gridPath.enabled = false;
            _followerEntity.enabled = true;

            _followerEntity.Teleport(transform.position);
            _snappedToGrid = false;

            _reachableNodes.Clear();
            _reachableNodesPath = null;
        }

        void OnStartTurn()
        {
            CalculateReachableNodes();
        }

        void OnFinishedAction()
        {
            CalculateReachableNodes();
        }

        void OnCalculatedReachableNodes(Pathfinding.Path path)
        {
            _reachableNodes.Clear();
            foreach(var node in _reachableNodesPath.allNodes)
            {
                _reachableNodes.Add(node.NodeIndex);
            }

            RebuildReachableVisuals();

            _calculatingReachableNodes = false;
        }

        void OnFoundGridPath(Pathfinding.Path path)
        {
            _gridPath.SetPath(path);
        }

        void OnDrawGizmos()
        {
            if(_reachableNodesPath != null)
            {
                foreach(var node in _reachableNodesPath.allNodes)
                {
                    const float sphereRadius = 0.05f;
                    Gizmos.DrawSphere((Vector3)node.position, sphereRadius);
                }
            }
        }
    }
}
