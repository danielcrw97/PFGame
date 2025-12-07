using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "StatusSO", menuName = "Scriptable Objects/Status/StatusSO")]
    public class StatusSO : GuidObjectSO
    {
        public StatusData StatusData;
    };
}
