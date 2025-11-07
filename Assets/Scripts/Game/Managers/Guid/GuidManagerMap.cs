using PFGame.Data;
using PFGame.Weapon;
using UnityEngine;

public static class GuidManagerMap
{
    public static GuidObjectManager<ActionData> ActionManager = new GuidObjectManager<ActionData>();
    public static GuidObjectManager<WeaponData> WeaponManager = new GuidObjectManager<WeaponData>();
    public static void ResetManagers()
    {
        ActionManager.GuidObjectMap.Clear();
        WeaponManager.GuidObjectMap.Clear();
    }
}
