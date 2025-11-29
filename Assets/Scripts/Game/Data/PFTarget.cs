using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFTarget
    {
        public PFCharacter CharacterTarget;
        public Vector3 Position;

        public PFTarget(PFCharacter target)
        {
            CharacterTarget = target;
            Position = Vector3.zero;
        }

        public PFTarget(Vector3 position)
        {
            CharacterTarget = null;
            Position = position;
        }

        public Vector3 GetPosition()
        {
            return CharacterTarget ? CharacterTarget.transform.position : Position;
        }

        public void Reset()
        {
            CharacterTarget = null;
            Position = Vector3.zero;
        }
    }
}
