using UnityEngine;

public class GlobalScriptableObject : ScriptableObject
{
    public string Name;
}

[CreateAssetMenu(fileName = "ExampleGlobalScriptableObject", menuName = "Scriptable Objects/GlobalSO/ExampleGlobalScriptableObject")]
public class ExampleGlobalScriptableObject : GlobalScriptableObject
{
    public int SomeData;
}
