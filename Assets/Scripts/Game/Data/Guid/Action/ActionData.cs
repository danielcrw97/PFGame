using NUnit.Framework;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Data
{
    public enum SelectionType
    {
        SingleTarget
    }

    public struct ActionData
    {
        public byte ActionCost;

        [Header("Targeting")]
        public SelectionType SelectionType;
        public PFCondition TargetCondition;
        public float Range;

        [Header("Behaviours")]

        [Header("Animation")]
        public AssetReferenceT<AnimationClip> AnimationReference;
        public bool ApplyEffectsOnHit;

        [Header("UI")]
        public AssetReferenceT<Sprite> ActionImage;
    }
}