using UnityEngine;

namespace PFGame.Dice
{
    public class GameDiceManager : BaseGameManager
    {
        public int RollDice(DiceRoll roll)
        {
            return RollDice(roll.DiceType, roll.NumDice);
        }

        public int RollDice(DiceType diceType, byte number)
        {
            int totalNumber = 0;
            for(int i = 0; i < number; ++i)
            {
                totalNumber += RollDiceType(diceType);
            }

            return totalNumber;
        }

        int RollDiceType(DiceType type)
        {
            int roll = Random.Range(1, (int)(type + 1));
            return roll;
        }
    }
}
