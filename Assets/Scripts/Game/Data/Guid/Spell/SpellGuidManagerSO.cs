using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "SpellGuidManagerSO", menuName = "Scriptable Objects/Spell/SpellGuidManager")]
    public class SpellGuidManagerSO : GuidObjectManagerSO<SpellSO>
    {
        protected override void AddToManager(SpellSO GuidObjectSO)
        {
            GuidManagerMap.SpellManager.AddGuidObject(GuidObjectSO.Guid.SysGuid, GuidObjectSO.SpellData);
        }

        protected override string GetTypeSearchString()
        {
            return "SpellSO";
        }

        protected override BaseGuidObjectManager GetGuidObjectManager()
        {
            return GuidManagerMap.SpellManager;
        }
    }
}
