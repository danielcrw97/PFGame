using HighlightPlus;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalHighlightSettings", menuName = "Scriptable Objects/GlobalSO/GlobalHighlightSettings")]
public class GlobalHighlightSettings : GlobalScriptableObject
{
    public HighlightProfile AllyHighlightSelection;
    public HighlightProfile EnemyHighlightSelection;
}
