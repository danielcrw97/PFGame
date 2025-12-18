using PFGame.Data;
using PFGame.Weapon;
using UnityEngine;

public static class GuidManagerMap
{
    public static GuidObjectManager<ActionData> ActionManager = new GuidObjectManager<ActionData>();
    public static GuidObjectManager<WeaponData> WeaponManager = new GuidObjectManager<WeaponData>();
    public static GuidObjectManager<StatusData> StatusManager = new GuidObjectManager<StatusData>();
    public static GuidObjectManager<SpellData> SpellManager = new GuidObjectManager<SpellData>();
    public static void ResetManagers()
    {
        ActionManager.Clear();
        WeaponManager.Clear();
        StatusManager.Clear();
        SpellManager.Clear();
    }
}
