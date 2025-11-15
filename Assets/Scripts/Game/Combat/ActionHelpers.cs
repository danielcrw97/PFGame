using PFGame.Character;
using PFGame.Data;

namespace PFGame.Combat
{
    public static class ActionHelpers
    {
        public static int GetRangeForAction(PFCharacter character, ActionData actionData)
        {
            PFExpressionContext expressionContext = new PFExpressionContext();
            expressionContext.Character = character;

            return actionData.Range != null ? actionData.Range.Evaluate(expressionContext) : 5;
        }
    }
}
