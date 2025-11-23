using UnityEngine;

namespace PFGame.Navigation
{
    public static class NavigationHelpers
    {
        public static readonly int SpeedPerNode = 5;

        public static float ConvertPFDistanceToWorldDistance(int distance)
        {
            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            return (distance / SpeedPerNode) * gridNodeSize;
        }

        public static int ConvertPFSpeedToNodeDistance(sbyte currentSpeed)
        {
            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            int singleActionReachableSpeed = ((int)((gridNodeSize * 1000.0f * currentSpeed) / SpeedPerNode)) + ((int)(1000.0f * gridNodeSize));
            return singleActionReachableSpeed;
        }

        public static byte ConvertPathLengthToActionCost(float pathLength, sbyte currentSpeed)
        {
            float gridNodeSize = AstarPath.active.data.gridGraph.nodeSize;
            float numNodes = pathLength / gridNodeSize;
            return (byte)Mathf.CeilToInt((numNodes * SpeedPerNode) / currentSpeed);
        }
    }
}
