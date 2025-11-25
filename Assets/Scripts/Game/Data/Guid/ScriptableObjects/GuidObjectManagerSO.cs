using Library;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuidObjectManagerSO<T> : ScriptableObject, ISerializationCallbackReceiver where T : GuidObjectSO
{
    public List<T> SerializableObjects;

    public void OnAfterDeserialize()
    {
    }

    public void OnBeforeSerialize()
    {
    }

    public void LoadGuidObjects()
    {
        if(Application.isPlaying)
        {
            foreach (T guidObject in SerializableObjects)
            {
                AddToManager(guidObject);
            }
        }
    }

#if UNITY_EDITOR
    [Button("Reload Guid Objects")]
    public void ReloadObjects()
    {
        SerializableObjects.Clear();

        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:" + GetTypeSearchString());
        SerializableObjects.Capacity = guids.Length;
        foreach (string guid in guids)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            T obj = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);

            SerializableObjects.Add(obj);
        }
    }
#endif

    protected abstract string GetTypeSearchString();

    protected abstract void AddToManager(T GuidObjectSO);
}
