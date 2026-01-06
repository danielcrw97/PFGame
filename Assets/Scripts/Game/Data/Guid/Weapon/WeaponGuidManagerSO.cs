using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "WeaponGuidManagerSO", menuName = "Scriptable Objects/Weapons/WeaponGuidManagerSO")]
    public class WeaponGuidManagerSO : GuidObjectManagerSO<WeaponSO>
    {
        protected override void AddToManager(WeaponSO GuidObjectSO)
        {
            GuidManagerMap.WeaponManager.AddGuidObject(GuidObjectSO.Guid.SysGuid, GuidObjectSO.WeaponData);
        }

        protected override string GetTypeSearchString()
        {
            return "WeaponSO";
        }

        protected override BaseGuidObjectManager GetGuidObjectManager()
        {
            return GuidManagerMap.WeaponManager;
        }
    }
}
