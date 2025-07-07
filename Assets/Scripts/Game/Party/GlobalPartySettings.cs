using UnityEngine;

[CreateAssetMenu(fileName = "GOPartySettings", menuName = "Scriptable Objects/GlobalSO/Party/GOPartySettings")]
public class GlobalPartySettings : GlobalScriptableObject
{
    public byte MaxPartySize = 4;
    public Vector2[] PartyFormations = new Vector2[4];
}
