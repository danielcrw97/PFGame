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
            int result = RollDice(diceRoll, out int diceNumber);

            int relativeResult = result - dc;

            CheckResult checkResult = CheckResult.Failure;
            if(relativeResult >= 0)
            {
                checkResult = CheckResult.Success;

                if (relativeResult >= s_critSuccessThreshold)
                {
                    checkResult = CheckResult.CriticalSuccess;
                }
            }
            else
            {
                checkResult = CheckResult.Failure;

                if (relativeResult <= s_critFailThreshold)
                {
                    checkResult = CheckResult.CriticalFailure;
                }
            }

            // Handling for NAT 20/NAT 1
            if(diceNumber == 20 && checkResult < CheckResult.CriticalSuccess)
            {
                checkResult = (CheckResult)((int)checkResult + 1);
            }
            else if (diceNumber == 1 && checkResult > CheckResult.CriticalFailure)
            {
                checkResult = (CheckResult)((int)checkResult - 1);
            }

            return checkResult;
        }

        public int RollDice(DiceRoll roll, out int o_diceNumber)
        {
            o_diceNumber = 0;
            return RollDice(roll.DiceType, roll.NumDice, ref o_diceNumber) + roll.Bonus;
        }

        public int RollDice(DiceType diceType, byte number, ref int diceNumber)
        {
            int totalNumber = 0;
            for(int i = 0; i < number; ++i)
            {
                diceNumber = RollDiceType(diceType);
                totalNumber += diceNumber;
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
