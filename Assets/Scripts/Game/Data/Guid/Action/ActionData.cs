using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Data
{
    public enum SelectionType
    {
        SingleTarget
    }

    [Serializable]
    public struct ActionData
    {
        public byte ActionCost;

        [Header("Targeting")]
        public SelectionType SelectionType;
        public float Range;

        [Header("Effects")]

        [Header("Animation")]
        public AssetReferenceT<AnimationClip> AnimationReference;
        public bool ApplyEffectsOnHit;

        [Header("UI")]
        public AssetReferenceT<Sprite> ActionImage;
    }
}