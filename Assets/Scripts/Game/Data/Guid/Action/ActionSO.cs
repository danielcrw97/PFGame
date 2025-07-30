using Sirenix.Serialization;
using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "ActionSO", menuName = "Scriptable Objects/Actions/ActionSO")]
    public class ActionSO : GuidObjectSO
    {
        public ActionData ActionData;
    }
}