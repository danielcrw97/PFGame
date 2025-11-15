using PFGame.Character;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFTarget
    {
        public PFCharacter CharacterTarget;
        public Vector3 Position;
        public bool HasEntity;

        public PFTarget(PFCharacter target)
        {
            CharacterTarget = target;
            Position = Vector3.zero;
            HasEntity = false;
        }

        public PFTarget(Vector3 position)
        {
            CharacterTarget = null;
            Position = position;
            HasEntity = false;
        }
    }
}
