using NUnit.Framework;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEngine;
using UnityEngine.ResourceManagement.Util;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "GlobalSOInitObject", menuName = "Scriptable Objects/App/GlobalSOInitObject")]
    public class GlobalSOInitObject : ScriptableObject
    {
        public List<GlobalScriptableObject> GlobalSOList;

#if UNITY_EDITOR
        [Button("Reload Guid Manager")]
        public void ReloadGlobalInitObjects()
        {
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:GlobalScriptableObject");
            GlobalSOList.Clear();
            GlobalSOList.Capacity = guids.Length;
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                GlobalScriptableObject obj = UnityEditor.AssetDatabase.LoadAssetAtPath<GlobalScriptableObject>(path);

                GlobalSOList.Add(obj);
            }
        }

        void OnValidate()
        {
            if(!Application.isPlaying)
            {
                ReloadGlobalInitObjects();
            }
        }
#endif

    }
}
