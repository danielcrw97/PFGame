using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Rolls
{
    public static class DiceRoller
    {
        public static int RollDice(DiceType type)
        {
            return UnityEngine.Random.Range(1, (byte)type);
        }
    }
}
