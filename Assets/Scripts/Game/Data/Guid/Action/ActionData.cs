using NUnit.Framework;
using Sirenix.Serialization;
using System;
using System.Collections;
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
        [Header("General")]
        public string Name;
        public byte ActionCost;
        public BitArray Traits;

        [Header("Targeting")]
        public SelectionType SelectionType;
        public PFCondition TargetCondition;
        public PFExpression Range;

        [Header("Behaviours")]
        public List<PFBehaviour> Behaviours;

        [Header("Animation")]
        public AssetReferenceT<AnimationClip> AnimationReference;
        public bool ApplyEffectsOnHit;

        [Header("UI")]
        public AssetReferenceT<Sprite> ActionImage;
    }
}