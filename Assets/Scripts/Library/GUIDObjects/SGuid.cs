using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Library
{
    [Serializable]
    public struct SGuid : IEquatable<SGuid>, ISerializationCallbackReceiver
    {
        public string GuidString;

        public Guid SysGuid { get { return _sysGuid; } }
        System.Guid _sysGuid;

        public static SGuid NullGuid = new SGuid { GuidString = null, _sysGuid = System.Guid.Empty };

        public static SGuid Generate()
        {
            SGuid guid;
            guid.GuidString = null;
            guid._sysGuid = System.Guid.NewGuid();

            return guid;
        }

        public SGuid(System.Guid guid)
        {
            GuidString = null;
            _sysGuid = guid;
        }

        public SGuid(SGuid copy)
        {
            GuidString = copy.GuidString;
            _sysGuid = copy._sysGuid;
        }

        public override int GetHashCode()
        {
            return _sysGuid.GetHashCode();
        }

        public bool Equals(SGuid other)
        {
            return _sysGuid == other._sysGuid;
        }

        public override bool Equals(object obj)
        {
            return Equals((SGuid)obj);
        }

        public void OnBeforeSerialize()
        {
            GuidString = _sysGuid.ToString("D");
        }

        public void OnAfterDeserialize()
        {
            if(GuidString == null)
            {
                _sysGuid = System.Guid.Empty;
            }
            else
            {
                _sysGuid = new System.Guid(GuidString);
            }
        }

        public static bool operator ==(SGuid lhs, SGuid rhs)
        {
            return lhs.Equals(rhs);
        }

        public static bool operator !=(SGuid lhs, SGuid rhs) => !(lhs == rhs);
    }
}
