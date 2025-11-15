using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Dice
{
    public enum DiceType : byte
    {
        D4 = 4,
        D6 = 6,
        D8 = 8,
        D10 = 10,
        D12 = 12,
        D20 = 20
    }

    public struct DiceRoll
    {
        public DiceType DiceType;
        public byte NumDice;
        public sbyte Bonus;

        public DiceRoll(DiceType diceType, byte numDice, sbyte bonus)
        {
            DiceType = diceType;
            NumDice = numDice;
            Bonus = bonus;
        }
    }
}
