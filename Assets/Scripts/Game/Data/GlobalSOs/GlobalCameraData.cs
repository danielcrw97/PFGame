using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "GlobalCameraData", menuName = "Scriptable Objects/GlobalSO/GlobalCameraData")]
public class GlobalCameraData : GlobalScriptableObject
{
    public AssetReferenceGameObject MainCameraBrain;
    public AssetReferenceGameObject IsometricCamera;
    public AssetReferenceGameObject IsometricCameraTarget;

    public Vector3 RotationDamping;
    public Vector3 PositionDamping;
    public float DistanceOffset;
}
