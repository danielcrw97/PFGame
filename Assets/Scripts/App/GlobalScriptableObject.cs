using Sirenix.OdinInspector;
using UnityEngine;

public class GlobalScriptableObject : SerializedScriptableObject
{
    public string Name;
}

[CreateAssetMenu(fileName = "ExampleGlobalScriptableObject", menuName = "Scriptable Objects/GlobalSO/ExampleGlobalScriptableObject")]
public class ExampleGlobalScriptableObject : GlobalScriptableObject
{
    public int SomeData;
}
