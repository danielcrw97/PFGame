using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "ActionGuidManagerSO", menuName = "Scriptable Objects/Actions/ActionGuidManager")]
    public class ActionGuidManagerSO : GuidObjectManagerSO<ActionSO>
    {
        protected override void AddToManager(ActionSO GuidObjectSO)
        {
            GuidManagerMap.ActionManager.AddGuidObject(GuidObjectSO.Guid.SysGuid, GuidObjectSO.ActionData);
        }

        protected override string GetTypeSearchString()
        {
            return "ActionSO";
        }

        protected override BaseGuidObjectManager GetGuidObjectManager()
        {
            return GuidManagerMap.ActionManager;
        }
    }
}
