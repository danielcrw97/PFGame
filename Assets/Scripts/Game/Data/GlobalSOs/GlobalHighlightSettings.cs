using HighlightPlus;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalHighlightSettings", menuName = "Scriptable Objects/GlobalSO/GlobalHighlightSettings")]
public class GlobalHighlightSettings : GlobalScriptableObject
{
    // Selection
    public HighlightProfile PartySelectedRing;

    // Hover
    public HighlightProfile PartyHoverHighlight;
    public HighlightProfile EnemyHoverHighlight;

    // Destination
    public HighlightProfile PartyDestinationDecal;

    // Grid outline
    public HighlightProfile PartyGridOutline;
    public HighlightProfile AllyGridOutline;
    public HighlightProfile EnemyGridOutline;
}
