using PFGame.Character;
using System;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFTarget : IEquatable<PFTarget>
    {
        Vector3 _position;
        public PFCharacter CharacterTarget;
        bool _valid;

        public Vector3 Position => GetPosition();
        public bool IsValid => _valid;

        public PFTarget(PFCharacter target)
        {
            CharacterTarget = target;
            _position = Vector3.zero;
            _valid = true;
        }

        public PFTarget(Vector3 position)
        {
            CharacterTarget = null;
            _position = position;
            _valid = true;
        }

        public Vector3 GetPosition()
        {
            return CharacterTarget ? CharacterTarget.transform.position : _position;
        }

        public void Reset()
        {
            CharacterTarget = null;
            _position = Vector3.zero;
        }

        public bool Equals(PFTarget other)
        {
            return CharacterTarget == other.CharacterTarget &&
                (Position - other.Position).sqrMagnitude < 0.001f;
        }
    }
}
