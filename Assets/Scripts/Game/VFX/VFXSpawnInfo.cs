using PFGame.Character;
using PFGame.Data;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.VFX
{
    [Flags]
    public enum VFXSpawnFlags
    {
        None = 0,
        FlattenDirection = 1 << 0,
    }

    public struct VFXSpawnInfo
    {
        public AssetReferenceGameObject VFXPrefab;
        public ContextualCharacterEnum CharacterSpawnEnum;
        public BoneType CharacterSpawnBone;
        public Vector3 Offset;
        public VFXSpawnFlags Flags;
    }
}
