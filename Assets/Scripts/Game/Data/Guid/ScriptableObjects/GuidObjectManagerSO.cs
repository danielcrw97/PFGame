using Library;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuidObjectManagerBase : SerializedScriptableObject
{
    public abstract void LoadGuidObjects();

    public abstract void ReloadObjects();
}

public abstract class GuidObjectManagerSO<T> : GuidObjectManagerBase, ISerializationCallbackReceiver where T : GuidObjectSO
{
    public List<T> SerializableObjects;

    public void OnAfterDeserialize()
    {
    }

    public void OnBeforeSerialize()
    {
    }

    public override void LoadGuidObjects()
    {
        if(Application.isPlaying)
        {
            GetGuidObjectManager().InitGuidArray(SerializableObjects.Count);

            foreach (T guidObject in SerializableObjects)
            {
                AddToManager(guidObject);
            }
        }
    }

#if UNITY_EDITOR
    [Button("Reload Guid Manager")]
    public override void ReloadObjects()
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

    protected abstract BaseGuidObjectManager GetGuidObjectManager();
}
