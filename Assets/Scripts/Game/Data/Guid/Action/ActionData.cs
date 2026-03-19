using NUnit.Framework;
using PFGame.Health;
using Sirenix.OdinInspector;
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
        MultiTarget,
        Cone,
        Line,
        Burst,
        Emanation,
        Self
    }

    [Flags]
    public enum SelectionFlags : byte
    {
        None = 0,
        AllowDuplicates = 1 << 0,
    }

    [Flags]
    public enum ActionFlags : byte
    {
        None = 0,
        AllowWhileProne = 1 << 0,
    }

    public struct ActionData
    {
        [Header("General")]
        public LocalizedString Name;
        public byte ActionCost;
        public ActionFlags ActionFlags;

        [Header("Traits")]
        public ActionTraits Traits;
        public WeaponTraits WeaponTraits;

        [Header("Targeting")]
        public SelectionType SelectionType;
        public SelectionFlags SelectionFlags;

        [ShowIf("SelectionType", SelectionType.MultiTarget)]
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