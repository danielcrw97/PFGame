using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "GlobalSelectionData", menuName = "Scriptable Objects/GlobalSO/GlobalSelectionData")]
    public class GlobalSelectionData : GlobalScriptableObject
    {
        public LayerMask SelectionLayerMask;
    }
}
