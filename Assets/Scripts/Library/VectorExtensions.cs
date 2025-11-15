
using UnityEngine;

namespace Library.Math
{
    public static class VectorExtensions
    {
        public static float GetXZDist(this Vector3 vector1, Vector3 vector2)
        {
            Vector3 flatVector = new Vector3(vector1.x, 0.0f, vector1.z);
            vector2.y = 0.0f;

            return Vector3.Distance(flatVector, vector2);
        }
    }
}
