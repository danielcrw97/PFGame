using NUnit.Framework;
using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace PFGame.Data
{
    public enum SelectionType
    {
        SingleTarget,
        MultiTarget
    }

    public struct ActionData
    {
        [Header("General")]
        public LocalizedString Name;
        public byte ActionCost;

        [Header("Traits")]
        public ActionTraits Traits;
        public WeaponTraits WeaponTraits;

        [Header("Targeting")]
        public SelectionType SelectionType;
        public sbyte NumTargets;
        public PFCondition TargetCondition;
        public int RangeConstant;
        public PFExpression RangeExpression;

        [Header("Behaviours")]
        public List<PFBehaviour> Behaviours;

        [Header("AI")]
        public ActionScorer ActionScorer;

        [Header("UI")]
        public AssetReferenceT<Sprite> ActionImage;
    }
}