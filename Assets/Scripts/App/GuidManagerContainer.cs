using NUnit.Framework;
using PFGame.Data;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

namespace App
{
    [CreateAssetMenu(fileName = "GuidManagerContainer", menuName = "Scriptable Objects/App/GuidManagerContainer")]
    public class GuidManagerContainer : ScriptableObject
    {
        public List<GuidObjectManagerBase> GuidObjectManagers;

        public void LoadGuidData()
        {
            foreach(GuidObjectManagerBase guidManager in GuidObjectManagers)
            {
                guidManager.LoadGuidObjects();
            }
        }

#if UNITY_EDITOR
        [Button("Reload All Guid Objects")]
        public void ReloadAllGuidObjects()
        {
            GuidObjectManagers.Clear();

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:GuidObjectManagerBase");
            GuidObjectManagers.Capacity = guids.Length;
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                GuidObjectManagerBase obj = UnityEditor.AssetDatabase.LoadAssetAtPath<GuidObjectManagerBase>(path);

                obj.ReloadObjects();
                GuidObjectManagers.Add(obj);
            }
        }
#endif
    }
}
