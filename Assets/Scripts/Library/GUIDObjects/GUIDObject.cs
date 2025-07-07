using System;
using System.ComponentModel;
using UnityEngine;

namespace GUIDObjects
{
    [Serializable]
    public class GuidScriptableObject : ScriptableObject, IEquatable<GuidScriptableObject>
    {
        [SerializeField]
        public Guid _guid;

        public Guid Guid { get { return _guid; } }

        public bool Equals(GuidScriptableObject other)
        {
            return _guid == other._guid;
        }

#if UNITY_EDITOR
        void Awake()
        {
            _guid = Guid.NewGuid();
        }
#endif
    }

    [Serializable]
    public struct GUIDObject : IEquatable<GUIDObject>
    {
        [SerializeField]
        Guid _guid;

        public Guid Guid { get { return _guid; } }

        public bool Equals(GUIDObject other)
        {
            return _guid == other._guid;
        }

#if UNITY_EDITOR
        void Awake()
        {
            _guid = Guid.NewGuid();
        }
#endif
    }
}
