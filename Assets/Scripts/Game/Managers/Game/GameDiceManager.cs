using UnityEngine;

namespace PFGame.Dice
{
    public class GameDiceManager : BaseGameManager
    {
        public static int s_critFailThreshold = -10;
        public static int s_critSuccessThreshold = 10;

        public CheckResult RollCheck(sbyte modifier, sbyte dc)
        {
            DiceRoll diceRoll = new DiceRoll(DiceType.D20, 1, modifier);
            int result = RollDice(diceRoll);

            int relativeResult = result - dc;

            if(relativeResult >= 0)
            {
                if(relativeResult >= s_critSuccessThreshold)
                {
                    return CheckResult.CriticalSuccess;
                }

                return CheckResult.Success;
            }
            else
            {
                if(relativeResult <= s_critFailThreshold)
                {
                    return CheckResult.CriticalFailure;
                }

                return CheckResult.Failure;
            }
        }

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
