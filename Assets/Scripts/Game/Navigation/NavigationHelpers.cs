using Sirenix.Utilities;
using UnityEngine;

namespace PFGame.Navigation
{
    public static class NavigationHelpers
    {
        public static readonly int SpeedPerNode = 5;

        public static float ConvertPFDistanceToRangeDistance(int distance)
        {
            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;

            // We apply this offset to account for being able to attack across diagonal nodes
            // This only works once though - reaching diagonal across two spaces would take a PF distance of 15
            float nodeOffset = gridNodeSize * 0.5f;
            return ((distance / SpeedPerNode) * gridNodeSize) + nodeOffset;
        }

        public static int ConvertPFSpeedToNodeDistance(sbyte currentSpeed)
        {
            if (currentSpeed == 0)
                return 0;

            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            int singleActionReachableSpeed = ((int)((gridNodeSize * 1000.0f * currentSpeed) / SpeedPerNode)) + ((int)(1000.0f * gridNodeSize));
            return singleActionReachableSpeed;
        }

        public static int ConvertRemainingActionsToNodeDistance(sbyte currentSpeed, byte remainingActions)
        {
            return ConvertPFSpeedToNodeDistance(currentSpeed) * remainingActions;
        }

        public static byte ConvertPathLengthToActionCost(Pathfinding.Path path, float pathLength, sbyte currentSpeed)
        {
            if (path.path.IsNullOrEmpty())
                return 0;

            if (path.StartNode == path.EndNode)
                return 0;


            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            float numNodes = pathLength / gridNodeSize;
            return (byte)Mathf.CeilToInt((numNodes * SpeedPerNode) / currentSpeed);
        }
    }
}
