using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Library
{
    [Serializable]
    public struct SGuid : IEquatable<SGuid>
    {
        public int a, b, c, d;

        public static SGuid NullGuid = new SGuid { a = 0, b = 0, c = 0, d = 0 };

        public static SGuid Generate()
        {
            SGuid guid;
            guid.a = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            guid.b = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            guid.c = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            guid.d = UnityEngine.Random.Range(int.MinValue, int.MaxValue);

            return guid;
        }

        public SGuid(System.Guid guid)
        {
            byte[] byteArray = guid.ToByteArray();
            a = BitConverter.ToInt32(byteArray, 0);
            b = BitConverter.ToInt32(byteArray, 4);
            c = BitConverter.ToInt32(byteArray, 8);
            d = BitConverter.ToInt32(byteArray, 12);
        }

        public SGuid(SGuid copy)
        {
            a = copy.a;
            b = copy.b;
            c = copy.c;
            d = copy.d;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine<int, int, int, int>(a, b, c, d);
        }

        public bool Equals(SGuid other)
        {
            return a == other.a
                && b == other.b
                && c == other.c
                && d == other.d;
        }

        public override bool Equals(object obj)
        {
            return Equals((SGuid)obj);
        }

        public static bool operator ==(SGuid lhs, SGuid rhs)
        {
            return lhs.Equals(rhs);
        }

        public static bool operator !=(SGuid lhs, SGuid rhs) => !(lhs == rhs);
    }
}
