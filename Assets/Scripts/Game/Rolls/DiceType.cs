using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Rolls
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
    }
}
