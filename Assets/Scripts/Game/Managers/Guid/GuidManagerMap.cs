using PFGame.Data;
using UnityEngine;

public static class GuidManagerMap
{
    public static GuidObjectManager<ActionData> ActionManager = new GuidObjectManager<ActionData>();

    public static void ResetManagers()
    {
        ActionManager.GuidObjectMap.Clear();
    }
}
