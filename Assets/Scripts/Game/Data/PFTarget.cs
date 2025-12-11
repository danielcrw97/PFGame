using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFTarget
    {
        Vector3 _position;
        public PFCharacter CharacterTarget;

        public Vector3 Position => GetPosition();

        public PFTarget(PFCharacter target)
        {
            CharacterTarget = target;
            _position = Vector3.zero;
        }

        public PFTarget(Vector3 position)
        {
            CharacterTarget = null;
            _position = position;
        }

        public Vector3 GetPosition()
        {
            return CharacterTarget ? CharacterTarget.transform.position : Position;
        }

        public void Reset()
        {
            CharacterTarget = null;
            _position = Vector3.zero;
        }
    }
}
