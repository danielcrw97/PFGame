using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionScorer", menuName = "Scriptable Objects/ActionScorer")]
public class ActionScorer : ScriptableObject
{
    public List<ActionScoreConsideration> Considerations;

    public float ScoreActionForTarget(ActionScoreParams scoreParams)
    {
        float finalValue = 1.0f;
        int numConsiderations = 0;

        foreach(ActionScoreConsideration consideration in Considerations)
        {
            finalValue *= consideration.EvaluateScore(scoreParams);
        }

        if (numConsiderations == 0)
        {
            Debug.LogWarning(string.Format("ActionScorer::ScoreActionForTarget - Scorer %s has no considerations", this.name));
            return 0.0f;
        }

        return Mathf.Pow(finalValue, 1.0f / numConsiderations);
    }
}

public struct ActionScoreParams
{
    public PFCharacter Source;
    public PFTarget Target;
    public ABPath PathToTarget;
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

public class ActionScoreMAPConsideration
{
    protected float GetNormalizedValue(ActionScoreParams scoreParams)
    {
        PFCombatComponent combatComp = scoreParams.Source.CombatComponent;
        if (combatComp.GetRemainingActions() >= 3)
            return 1.0f;

        if (combatComp.GetRemainingActions() >= 2)
            return 0.5f;
    }
}
