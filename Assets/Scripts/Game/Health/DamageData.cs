using PFGame.Dice;
using System;
using UnityEngine;

namespace PFGame.Health
{
    [Flags]
    public enum DamageFlags
    {
        None = 0,
        DealDouble = 1,
    }

    public struct DamageRoll
    {
        public DamageType DamageType;
        public DiceRoll DiceRoll;
    }
}
