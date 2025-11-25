using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Library
{
    public struct SGuid : IEquatable<SGuid>, ISerializationCallbackReceiver
    {
        public Guid SysGuid;

        public static SGuid NullGuid = new SGuid { SysGuid = System.Guid.Empty };

        public static SGuid Generate()
        {
            SGuid guid;
            guid.SysGuid = System.Guid.NewGuid();

            return guid;
        }

        public SGuid(System.Guid guid)
        {
            SysGuid = guid;
        }

        public SGuid(SGuid copy)
        {
            SysGuid = copy.SysGuid;
        }

        public override int GetHashCode()
        {
            return SysGuid.GetHashCode();
        }

        public bool Equals(SGuid other)
        {
            return SysGuid == other.SysGuid;
        }

        public override bool Equals(object obj)
        {
            return Equals((SGuid)obj);
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
        }

        public static bool operator ==(SGuid lhs, SGuid rhs)
        {
            return lhs.Equals(rhs);
        }

        public static bool operator !=(SGuid lhs, SGuid rhs) => !(lhs == rhs);
    }
}
