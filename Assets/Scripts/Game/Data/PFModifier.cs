using NUnit.Framework;
using PFGame.Character;
using PFGame.Data;
using PFGame.Debug;
using System;
using System.Collections.Generic;
using UnityEngine;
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
        Attack = 1 << 0,
        AC = 1 << 1,
        Perception = 1 << 2,
        Fortitude = 1 << 3,
        Reflex = 1 << 4,
        Will = 1 << 5,
        WeaponAttack = 1 << 6,
        Speed = 1 << 6,
        Check = 1 << 7,
        DC = 1 << 8,

        All = 0xFFFFFFFF
    }

    public struct PFModifier
    {
        public sbyte ModifierAmount;
        public ModifierType ModifierType;
        public ModifierValidityFlags ValidityFlags;
        public PFCondition Condition;

        public static void AddValidityFlagsFromActionTraits(ActionTraits _actionTraits, ref ModifierValidityFlags validityFlags)
        {
            if (_actionTraits.HasFlag(ActionTraits.Attack))
                validityFlags = validityFlags | ModifierValidityFlags.Attack;
        }

        public static void AddValidityFlagsFromProficiency(PFProficiency proficiency, ref ModifierValidityFlags validityFLags)
        {
            switch(proficiency)
            {
                case PFProficiency.AC:
                    validityFLags = validityFLags | ModifierValidityFlags.AC;
                    break;

                case PFProficiency.Perception:
                    validityFLags = validityFLags | ModifierValidityFlags.Perception;
                    break;

                case PFProficiency.Fortitude:
                    validityFLags = validityFLags | ModifierValidityFlags.Fortitude;
                    break;

                case PFProficiency.Reflex:
                    validityFLags = validityFLags | ModifierValidityFlags.Reflex;
                    break;

                case PFProficiency.Will:
                    validityFLags = validityFLags | ModifierValidityFlags.Will;
                    break;

                case PFProficiency.SimpleWeapons:
                case PFProficiency.MartialWeapons:
                case PFProficiency.AdvancedWeapons:
                    validityFLags = validityFLags | ModifierValidityFlags.WeaponAttack;
                    break;
            }
        }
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

        public bool TryAddModifierToBlock(PFModifier modifier, LocalizedString reason, ModifierValidityFlags validityFlags)
        {
            if(modifier.ModifierAmount == 0)
            {
                GameLogger.LogWarning(string.Format("ModifierBlock::AddModifierToBlock - Modifier with reason {0} has no modifier amount, data needs adjusting."
                    , reason != null ? reason.GetLocalizedString() : ""));

                return false;
            }

            // Modifier not valid!
            if((modifier.ValidityFlags & validityFlags) == 0)
            {
                return false;
            }

            bool isBonus = modifier.ModifierAmount > 0;
            bool addedModifier = false;
            switch(modifier.ModifierType)
            {
                case ModifierType.Untyped:
                    if(UntypedModifiers == null)
                        UntypedModifiers = new List<ModifierInfo>();

                    ModifierInfo modifierInfo = new ModifierInfo(modifier.ModifierAmount, reason);
                    UntypedModifiers.Add(modifierInfo);
                    addedModifier = true;
                    break;

                case ModifierType.Item:
                    if(isBonus)
                    {
                        addedModifier = AddModifierIfBigger(ref ItemBonus, modifier, reason);
                    }
                    else
                    {
                        addedModifier = AddModifierIfBigger(ref ItemPenalty, modifier, reason);
                    }
                    break;

                case ModifierType.Status:
                    if(isBonus)
                    {
                        addedModifier = AddModifierIfBigger(ref StatusBonus, modifier, reason);
                    }
                    else
                    {
                        addedModifier = AddModifierIfBigger(ref StatusPenalty, modifier, reason);
                    }
                    break;

                case ModifierType.Circumstance:
                    if(isBonus)
                    {
                        addedModifier = AddModifierIfBigger(ref CircumstanceBonus, modifier, reason);
                    }
                    else
                    {
                        addedModifier = AddModifierIfBigger(ref CircumstancePenalty, modifier, reason);

                    }
                    break;

                default:
                    break;
            }

            return addedModifier;
        }

        bool AddModifierIfBigger(ref ModifierInfo modifierInfo, PFModifier modifier, LocalizedString reason)
        {
            if(MathF.Abs(modifier.ModifierAmount) > MathF.Abs(modifierInfo.Modifier))
            {
                modifierInfo.Modifier = modifier.ModifierAmount;
                modifierInfo.ReasonString = reason;

                return true;
            }

            return false;
        }
    }
}
