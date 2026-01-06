using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "StatusGuidManagerSO", menuName = "Scriptable Objects/Status/StatusGuidManager")]
    public class StatusGuidManagerSO : GuidObjectManagerSO<StatusSO>
    {
        protected override void AddToManager(StatusSO GuidObjectSO)
        {
            GuidManagerMap.StatusManager.AddGuidObject(GuidObjectSO.Guid.SysGuid, GuidObjectSO.StatusData);
        }

        protected override string GetTypeSearchString()
        {
            return "StatusSO";
        }

        protected override BaseGuidObjectManager GetGuidObjectManager()
        {
            return GuidManagerMap.StatusManager;
        }
    }
}
