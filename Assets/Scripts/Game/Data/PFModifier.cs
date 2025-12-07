using System;

namespace PFGame
{
    public enum ModifierType
    {
        Untyped,
        Circumstance,
        Status,
        Item,
        Map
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
        public sbyte BonusAmount;
        public ModifierType BonusType;
        public ModifierValidityFlags ValidityFlags;
    }
}
