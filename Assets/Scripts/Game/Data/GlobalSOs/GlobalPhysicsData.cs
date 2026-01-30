using UnityEngine;

[CreateAssetMenu(fileName = "GlobalPhysicsData", menuName = "Scriptable Objects/GlobalSO/PhysicsData")]
public class GlobalPhysicsData : GlobalScriptableObject
{
    public LayerMask CharacterLayer;

    public LayerMask NavigationLayers;
}
