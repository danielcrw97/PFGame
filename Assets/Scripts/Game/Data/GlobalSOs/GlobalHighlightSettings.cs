using HighlightPlus;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalHighlightSettings", menuName = "Scriptable Objects/GlobalSO/GlobalHighlightSettings")]
public class GlobalHighlightSettings : GlobalScriptableObject
{
    public HighlightProfile AllySelectedHighlight;
    public HighlightProfile AllyHoverHighlight;
    public HighlightProfile AllyDestinationHighlight;

    public HighlightProfile EnemySelectedHighlight;
    public HighlightProfile EnemyHoverHighlight;
}
