using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/Level/LevelData")]
public class LevelData : ScriptableObject
{
    public AssetReference SceneRef;
    public string LevelName;
    public Vector3 SpawnPosition;
    public Vector3 SpawnFacingDir;

    // TODO Temp for the prototype to set up heros statically for the level
    // In future heros will be added to the party dynamically and persist across levels
    public List<AssetReferenceGameObject> LevelHeros; 
}
