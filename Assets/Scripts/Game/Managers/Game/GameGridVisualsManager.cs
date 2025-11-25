using Cysharp.Threading.Tasks;
using Data;
using HighlightPlus;
using Pathfinding;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace PFGame.Combat
{
    public struct GridRowInfo
    {
        public int MinNodeIndex;
        public int MaxNodeIndex;
    }

    public class GameGridVisualsManager : BaseGameManager
    {
        HighlightEffect _moveableAreaVisualisation;

        HighlightEffect _moveTargetVisuals;
        GraphNode _moveTargetNode;

        Dictionary<int, GridRowInfo> _movableNodesRowInfo = new Dictionary<int, GridRowInfo>();

        public override UniTask OnLoadLevel(LevelData levelData)
        {
            InitMovableAreaVisuals();

            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();
            _moveTargetVisuals = GameObject.Instantiate(highlightSettings.GridMoveTargetPrefab.LoadAssetAsync().WaitForCompletion()).GetComponent<HighlightEffect>();
            Unity.Assertions.Assert.IsNotNull(_moveTargetVisuals, "GameGridVisualsManager::OnLoadLevel - Could not create highlight effect for move target.");

            return UniTask.CompletedTask;
        }

        public override void OnUnloadLevel()
        {
            base.OnUnloadLevel();

            if(_moveableAreaVisualisation)
            {
                if(_moveableAreaVisualisation.TryGetComponent<MeshFilter>(out MeshFilter meshFilter))
                {
                    Object.Destroy(meshFilter.mesh);
                }

                GameObject.Destroy(_moveableAreaVisualisation.gameObject);
            }

            _moveTargetNode = null;
            if(_moveTargetVisuals)
            {
                GameObject.Destroy(_moveTargetVisuals);
            }
        }

        public void SetupMovableAreaVisuals(ConstantPath movableAreaNodes)
        {
            GridGraph gridGraph = AstarPath.active.data.gridGraph;
            float nodeSize = gridGraph.nodeSize;

            MeshFilter filter = _moveableAreaVisualisation.GetComponent<MeshFilter>();
            MeshRenderer renderer = _moveableAreaVisualisation.GetComponent<MeshRenderer>();

            // Cleanup old mesh
            if(filter.mesh)
            {
                Object.Destroy(filter.mesh);
                filter.mesh = null;
            }

            Mesh visualMesh = new Mesh();

            List<Vector3> meshVerts = new List<Vector3>();
            List<Vector3> meshNormals = new List<Vector3>();
            List<int> meshTriangles = new List<int>();

            CreateMovableNodesRowInfo(movableAreaNodes);

            foreach(var rowInfo in _movableNodesRowInfo)
            {
                int zCoord = rowInfo.Key;
                for(int xCoord = rowInfo.Value.MinNodeIndex; xCoord <= rowInfo.Value.MaxNodeIndex; ++xCoord)
                {
                    GridNodeBase node = gridGraph.GetNode(xCoord, zCoord);

                    Vector3 pos = (Vector3)node.position;

                    const float nodeSizeScalar = 0.95f;
                    float halfNodeSize = (nodeSize / 2.0f) * nodeSizeScalar;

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
            }

            for (int i = 0; i < meshVerts.Count; ++i)
            {
                Vector3 vertPos = meshVerts[i];

                const float rayStartOffset = 3.0f;
                Vector3 rayPos = vertPos + (Vector3.up * rayStartOffset);
                if (Physics.SphereCast(new Ray(rayPos, Vector3.down), 0.05f, out RaycastHit hit, 5.0f, -1, QueryTriggerInteraction.Ignore))
                {
                    meshVerts[i] = (Vector3)hit.point;
                }
            }

            visualMesh.SetVertices(meshVerts);
            visualMesh.SetTriangles(meshTriangles, 0);

            visualMesh.RecalculateNormals();
            visualMesh.RecalculateBounds();

            filter.mesh = visualMesh;

            _moveableAreaVisualisation.gameObject.SetActive(true);
            _movableNodesRowInfo.Clear();
        }

        public void ClearMovableAreaVisuals()
        {
            if (_moveableAreaVisualisation)
            {
                _moveableAreaVisualisation.gameObject.SetActive(false);
            }

            MeshFilter filter = _moveableAreaVisualisation.GetComponent<MeshFilter>();
            if(filter.mesh)
            {
                Object.Destroy(filter.mesh);
                filter.mesh = null;
            }
        }

        public void SetMoveTargetNode(GraphNode node)
        {
            if (_moveTargetNode == node)
                return;

            _moveTargetNode = node;

            if(!_moveTargetVisuals.gameObject.activeSelf)
            {
                _moveTargetVisuals.gameObject.SetActive(true);
            }

            const float upOffset = 0.5f;
            _moveTargetVisuals.transform.position = (Vector3)node.position + (Vector3.up * upOffset);
        }

        public void ClearMoveTarget()
        {
            _moveTargetNode = null;

            if(_moveTargetVisuals.gameObject.activeSelf)
            {
                _moveTargetVisuals.gameObject.SetActive(false);
            }
        }

        void InitMovableAreaVisuals()
        {
            GlobalHighlightSettings highlightSettings = GlobalSOManager.GetGlobalSO<GlobalHighlightSettings>();
            Material highlightMat = highlightSettings.MovableAreaMaterial.LoadAssetAsync().WaitForCompletion();

            GameObject movableAreaVisuals = new GameObject("MovableAreaVisuals");

            movableAreaVisuals.AddComponent<MeshFilter>();

            MeshRenderer meshRenderer = movableAreaVisuals.AddComponent<MeshRenderer>();
            meshRenderer.material = highlightMat;

            meshRenderer.enabled = false;

            _moveableAreaVisualisation = movableAreaVisuals.AddComponent<HighlightEffect>();
            _moveableAreaVisualisation.ignoreObjectVisibility = true;
            _moveableAreaVisualisation.ProfileLoad(highlightSettings.MovableAreaVisuals);
            _moveableAreaVisualisation.highlighted = true;
            _moveableAreaVisualisation.gameObject.SetActive(false);
        }

        // Generates the minimum and maximum node for each row we want to visualise
        // This means that we still keep non movable areas inside the visualisation bounds when we create the mesh
        void CreateMovableNodesRowInfo(ConstantPath moveableAreaNodes)
        {
            foreach(GridNode node in moveableAreaNodes.allNodes)
            {
                int zCoord = node.ZCoordinateInGrid;
                int xCoord = node.XCoordinateInGrid;

                if (!_movableNodesRowInfo.ContainsKey(zCoord))
                {
                    GridRowInfo rowInfo = new GridRowInfo()
                    {
                        MinNodeIndex = xCoord,
                        MaxNodeIndex = xCoord
                    };

                    _movableNodesRowInfo.Add(zCoord, rowInfo);
                }
                else
                {
                    GridRowInfo rowInfo = _movableNodesRowInfo[zCoord];

                    int minValue = Mathf.Min(xCoord, rowInfo.MinNodeIndex);
                    int maxValue = Mathf.Max(xCoord, rowInfo.MaxNodeIndex);

                    _movableNodesRowInfo[zCoord] = new GridRowInfo()
                    {
                        MinNodeIndex = minValue,
                        MaxNodeIndex = maxValue
                    };
                }
            }
        }
    }
}
