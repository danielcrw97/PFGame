using PFGame.Dice;
using System;
using UnityEngine;

namespace PFGame.Health
{
    [Flags]
    public enum DamageFlags
    {
        None = 0,
        DealDouble = 1 << 0,
        DealHalf = 1 << 1,
    }

    public struct DamageRoll
    {
        public DamageType DamageType;
        public DiceRoll DiceRoll;

        public bool IsEmpty()
        {
            return DiceRoll.NumDice > 0;
        }
    }

    public struct DamageResult
    {
        public DamageType DamageType;
        public int DamageAmount;
    }
}
