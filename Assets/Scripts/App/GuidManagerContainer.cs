using PFGame.Data;
using UnityEngine;

namespace App
{
    [CreateAssetMenu(fileName = "GuidManagerContainer", menuName = "Scriptable Objects/App/GuidManagerContainer")]
    public class GuidManagerContainer : ScriptableObject
    {
        public ActionGuidManagerSO ActionGuidObjectList;

        public void LoadGuidData()
        {
            ActionGuidObjectList.LoadGuidObjects();
        }
    }
}
