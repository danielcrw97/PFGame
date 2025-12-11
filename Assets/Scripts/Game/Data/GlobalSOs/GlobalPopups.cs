using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "GlobalPopups", menuName = "Scriptable Objects/GlobalSO/GlobalPopups")]
    public class GlobalPopups : GlobalScriptableObject
    {
        public DamageNumbersPro.DamageNumberMesh InfoText;
        public DamageNumbersPro.DamageNumberMesh DamageResult;
    }
}
