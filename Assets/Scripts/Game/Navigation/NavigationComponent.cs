using Drawing;
using HighlightPlus;
using NUnit.Framework;
using Pathfinding;
using PFGame.Combat;
using PFGame.Debug;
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

        // Movement reachable nodes tracking
        ConstantPath _reachableNodesPath;
        HashSet<uint> _reachableNodes = new HashSet<uint>();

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

            _combatComp = GetComponent<PFCombatComponent>();
            if (_combatComp)
            {
                _combatComp.AddedToEncounterEvent += OnEnterEncounter;
                _combatComp.RemovedFromEncounterEvent += OnExitEncounter;
                _combatComp.TurnStartEvent += OnStartTurn;
                _combatComp.StartActionEvent += OnStartAction;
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

            CleanupReachableNodes();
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

        public void OnPostLoad()
        {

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

            if(FinishedGridMovementEvent != null)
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
                return _gridPath.reachedDestination || _gridPath.reachedEndOfPath || !_gridPath.hasPath;
            }
            else
            {
                return _followerEntity.reachedDestination || _followerEntity.reachedEndOfPath || !_followerEntity.hasPath;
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
                var path = ABPath.Construct(_followerEntity.position, destination, OnFindPath);
                AstarPath.StartPath(path);
            }
        }

        public void CalculatePathSyncronously(Pathfinding.Path path)
        {
            if(_snappedToGrid)
            {
                _gridSeeker.StartPath(path);
            }
            else
            {
                AstarPath.StartPath(path);
            }

            path.BlockUntilCalculated();
        }

        public void Teleport(Vector3 destination)
        {
            if(_snappedToGrid)
            {
                _gridPath.Teleport(destination, true);
            }
            else
            {
                _followerEntity.Teleport(destination, true);
            }
        }

        public int GetActionCostToGetWithinRange(Vector3 target, int range)
        {
            ABPath quickestPath = CalculatePathWithinRangeAndLoS(target, range);
            return NavigationHelpers.ConvertPathLengthToActionCost(quickestPath, quickestPath.GetTotalLength(), _characterComp.GetCurrentSpeed());
        }

        // Calculates a path within range of a position, that also is not obstructed by an obstacle
        public ABPath CalculatePathWithinRangeAndLoS(Vector3 target, int range)
        {
            ABPath abPath = ABPath.Construct(transform.position, target);
            CalculatePathWithinRangeAndLoS(target, range, abPath);
            return abPath;
        }

        public ABPath CalculateNearestPathToPosition(Vector3 target)
        {
            ABPath abPath = ABPath.Construct(transform.position, target);

            sbyte currentSpeed = _characterComp.GetCurrentSpeed();
            int maxTraversalDist = NavigationHelpers.ConvertRemainingActionsToNodeDistance(currentSpeed, _combatComp.GetRemainingActions());

            abPath.endingCondition = new EndingConditionDistance(abPath, maxTraversalDist);
            abPath.calculatePartial = true;

            _gridSeeker.StartPath(abPath, null);
            abPath.BlockUntilCalculated();

            return abPath;
        }

        public void CalculatePathWithinRangeAndLoS(Vector3 target, int range, ABPath abPath)
        {
            float rangeToUse = NavigationHelpers.ConvertPFDistanceToRangeDistance(range);

            EndingConditionProximity proximityCondition = new EndingConditionProximity(abPath, NavigationHelpers.ConvertPFDistanceToRangeDistance(range));
            EndingConditionVisibility visibilityCondition = new EndingConditionVisibility(abPath);

            abPath.endingCondition = new EndingConditionAnd(abPath, proximityCondition, visibilityCondition);
            _gridSeeker.StartPath(abPath, null);
            abPath.BlockUntilCalculated();
        }

        public void SnapToCombatGrid()
        {
            AstarPath graph = AstarPath.active;
            Unity.Assertions.Assert.IsNotNull(graph);

            GraphNode currentNode = graph.GetNearest(transform.position).node;
            GraphNode desiredNode = null;

            Unity.Assertions.Assert.IsNotNull(currentNode, "NavigationComponent::SnapToCombatGrid - Could not find current node for character!");

            GameNavigationManager navManager = GameManagerMap.GetManager<GameNavigationManager>();
            if(!navManager.IsNodeBlockedByAnyAgent(currentNode))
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
                    if (navManager.IsNodeBlockedByAnyAgent(foundNode))
                        continue;

                    desiredNode = foundNode;
                    break;
                }

                if (desiredNode == null)
                {
                    const int extendedNodeSearchLength = 10;
                    foundNodes = PathUtilities.BFS(currentNode, extendedNodeSearchLength, -1);

                    // TODO - We should only really sort the initial ones, sorting the whole list is a not needed performance cost
                    foundNodes.Sort((GraphNode a, GraphNode b) => (int)Mathf.Sign(Vector3.SqrMagnitude((Vector3)a.position - transform.position) - Vector3.SqrMagnitude((Vector3)b.position - transform.position)));


                    foreach (GraphNode foundNode in foundNodes)
                    {
                        if (navManager.IsNodeBlockedByAnyAgent(foundNode))
                            continue;

                        desiredNode = foundNode;
                        break;
                    }
                }
            }

            if(desiredNode != null)
            {
                Vector3 desiredPos = (Vector3)currentNode.position;
                _followerEntity.Teleport(desiredPos);
            }
            else
            {
                GameLogger.LogError("NavigationComponent::SnapToCombatGrid - Could not find node to snap the character to! Need backup for this.");
            }

            SingleNodeBlocker blocker = GetMainNodeBlocker();
            if (blocker)
            {
                blocker.BlockAtCurrentPosition();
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
            if (_reachableNodesPath != null)
            {
                _reachableNodesPath.Release(this);
            }
            _reachableNodesPath = null;

            byte remainingActions = _combatComp.GetRemainingActions();
            if(remainingActions == 0)
            {
                return;
            }

            _calculatingReachableNodes = true;

            sbyte currentSpeed = _characterComp.GetCurrentSpeed();
            int reachableSpeed = NavigationHelpers.ConvertPFSpeedToNodeDistance(currentSpeed) * remainingActions;

            _reachableNodesPath = ConstantPath.Construct(transform.position, reachableSpeed, null);
            _reachableNodesPath.Claim(this);
            _gridSeeker.StartPath(_reachableNodesPath, OnCalculatedReachableNodes);
        }

        public bool CanReachNode(GraphNode node)
        {
            return _reachableNodes.Contains(node.NodeIndex);
        }

        public void CleanupReachableNodes()
        {
            _reachableNodes.Clear();
            if (_reachableNodesPath != null)
            {
                _reachableNodesPath.Release(this);
            }

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            if(gridVisualsManager != null)
            {
                gridVisualsManager.ClearMovableAreaVisuals();
            }

            _reachableNodesPath = null;
        }

        void OnEnterEncounter()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            SnapToCombatGrid();

            _followerEntity.enabled = false;
            _gridPath.enabled = true;
        }

        void OnExitEncounter()
        {
            _gridPath.enabled = false;
            _followerEntity.enabled = true;

            _followerEntity.Teleport(transform.position);
            _snappedToGrid = false;

            CleanupReachableNodes();
        }

        void OnStartTurn()
        {
            CalculateReachableNodes();
        }

        void OnStartAction()
        {
            CleanupReachableNodes();
        }

        void OnFinishedAction()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(_snappedToGrid && encounterManager.GetActiveCharacter() == _characterComp)
            {
                CalculateReachableNodes();
            }
        }

        void OnCalculatedReachableNodes(Pathfinding.Path path)
        {
            _reachableNodes.Clear();
            foreach(var node in _reachableNodesPath.allNodes)
            {
                _reachableNodes.Add(node.NodeIndex);
            }

            if(_characterComp.IsHero())
            {
                GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
                gridVisualsManager.SetupMovableAreaVisuals(_reachableNodesPath);
            }

            _calculatingReachableNodes = false;
        }

        void OnFoundGridPath(Pathfinding.Path path)
        {
            _gridPath.SetPath(path);
        }
    }
}
