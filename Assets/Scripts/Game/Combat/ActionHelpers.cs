using PFGame.Character;
using PFGame.Data;
using System;

namespace PFGame.Combat
{
    public static class ActionHelpers
    {
        public static int GetRangeForAction(PFCharacter character, in ActionData actionData)
        {
            PFExpressionContext expressionContext = new PFExpressionContext();
            expressionContext.Character = character;

            return actionData.RangeExpression != null ? actionData.RangeExpression.Evaluate(expressionContext) : actionData.RangeConstant;
        }

        public static bool IsCharacterValidActionTarget(PFCharacter source, PFCharacter target, Guid actionGuid)
        {
            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(actionGuid, out bool success);
            if (!success)
                return false;

            if (actionData.Traits.HasFlag(ActionTraits.Hostile))
                return false;

            return true;
        }
    }
}
