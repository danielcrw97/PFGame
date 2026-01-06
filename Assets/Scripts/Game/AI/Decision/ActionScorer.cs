using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionScorer", menuName = "Scriptable Objects/AI/ActionScorer")]
public class ActionScorer : SerializedScriptableObject
{
    public List<ActionScoreConsideration> Considerations;

    public float ScoreActionForTarget(ActionScoreParams scoreParams)
    {
        float finalValue = 1.0f;

        int numConsiderations = Considerations.Count;
        if (numConsiderations == 0)
        {
            GameLogger.LogWarning(string.Format("ActionScorer::ScoreActionForTarget - Scorer %s has no considerations", this.name));
            return 0.0f;
        }

        foreach (ActionScoreConsideration consideration in Considerations)
        {
            finalValue *= consideration.EvaluateScore(scoreParams);
        }

        return Mathf.Pow(finalValue, 1.0f / numConsiderations);
    }
}

public struct ActionScoreParams
{
    public PFCharacter Source;
    public PFTarget Target;
    public ABPath PathForAction;
    public byte TotalCost;
}

public abstract class ActionScoreConsideration
{
    public AnimationCurve ScoreCurve;

    public float EvaluateScore(ActionScoreParams scoreParams)
    {
        return ScoreCurve.Evaluate(GetNormalizedValue(scoreParams));
    }

    protected abstract float GetNormalizedValue(ActionScoreParams scoreParams);
}

public class ActionScoreMAPConsideration : ActionScoreConsideration
{
    protected override float GetNormalizedValue(ActionScoreParams scoreParams)
    {
        PFCombatComponent combatComp = scoreParams.Source.CombatComponent;
        MAPLevel mapLevel = combatComp.GetMapLevel();
        if (mapLevel == MAPLevel.Second)
            return 0.0f;

        if (mapLevel == MAPLevel.First)
            return 0.5f;

        return 1.0f;
    }
}

public class ActionScoreCostConsideration : ActionScoreConsideration
{
    protected override float GetNormalizedValue(ActionScoreParams scoreParams)
    {
        return Mathf.Clamp(1.0f - (scoreParams.TotalCost / 3.0f), 0.0f, 1.0f);
    }
}
