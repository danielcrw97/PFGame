using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

namespace PFGame
{
    public enum ModifierType
    {
        Untyped,
        Circumstance,
        Status,
        Item,
    }

    [Flags]
    public enum ModifierValidityFlags : long
    {
        None = 0,
        All = 1 << 0,
        AC = 1 << 1,
        Perception = 1 << 2,
        Fortitude = 1 << 3,
        Reflex = 1 << 4,
        Will = 1 << 5,
        Speed = 1 << 6,
        Actions = 1 << 7
    }

    public struct PFModifier
    {
        public sbyte ModifierAmount;
        public ModifierType ModifierType;
        public ModifierValidityFlags ValidityFlags;
    }

    public struct ModifierInfo
    {
        public sbyte Modifier;
        public LocalizedString ReasonString;

        public ModifierInfo(sbyte modifier)
        {
            this.Modifier = modifier;
            ReasonString = null;
        }

        public ModifierInfo(sbyte modifier, LocalizedString reasonString)
        {
            Modifier = modifier;
            ReasonString = reasonString;
        }
    }

    public struct ModifierBlock
    {
        public ModifierInfo ItemBonus;
        public ModifierInfo ItemPenalty;
        public ModifierInfo StatusBonus;
        public ModifierInfo StatusPenalty;
        public ModifierInfo CircumstanceBonus;
        public ModifierInfo CircumstancePenalty;

        public List<ModifierInfo> UntypedModifiers;

        public sbyte GetResultFromModifiers(sbyte profBonus)
        {
            sbyte finalResult = (sbyte)(profBonus + ItemBonus.Modifier + ItemPenalty.Modifier + StatusBonus.Modifier + StatusPenalty.Modifier + CircumstanceBonus.Modifier + CircumstancePenalty.Modifier);
            if (UntypedModifiers == null)
                return finalResult;

            foreach(ModifierInfo modifierInfo in UntypedModifiers)
            {
                finalResult += modifierInfo.Modifier;
            }

            return finalResult;
        }

        public void AddModifierToBlock(PFModifier modifier, LocalizedString reason)
        {
            bool isBonus = modifier.ModifierAmount > 0;

            switch(modifier.ModifierType)
            {
                case ModifierType.Untyped:
                    if(UntypedModifiers == null)
                        UntypedModifiers = new List<ModifierInfo>();

                    ModifierInfo modifierInfo = new ModifierInfo(modifier.ModifierAmount, reason);
                    UntypedModifiers.Add(modifierInfo);
                    break;

                case ModifierType.Item:
                    if(isBonus)
                    {
                        TryAddModifierToBlock(ref ItemBonus, modifier, reason);
                    }
                    else
                    {
                        TryAddModifierToBlock(ref ItemPenalty, modifier, reason);
                    }
                    break;

                case ModifierType.Status:
                    if(isBonus)
                    {
                        TryAddModifierToBlock(ref StatusBonus, modifier, reason);
                    }
                    else
                    {
                        TryAddModifierToBlock(ref StatusPenalty, modifier, reason);
                    }
                    break;

                case ModifierType.Circumstance:
                    if(isBonus)
                    {
                        TryAddModifierToBlock(ref CircumstanceBonus, modifier, reason);
                    }
                    else
                    {
                        TryAddModifierToBlock(ref CircumstancePenalty, modifier, reason);

                    }
                    break;

                default:
                    break;
            }
        }

        void TryAddModifierToBlock(ref ModifierInfo modifierInfo, PFModifier modifier, LocalizedString reason)
        {
            if(MathF.Abs(modifier.ModifierAmount) > MathF.Abs(modifierInfo.Modifier))
            {
                modifierInfo.Modifier = modifier.ModifierAmount;
                modifierInfo.ReasonString = reason;
            }
        }
    }
}
