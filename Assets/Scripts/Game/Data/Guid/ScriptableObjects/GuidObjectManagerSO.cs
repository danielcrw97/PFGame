using Library;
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

    protected abstract void AddToManager(T GuidObjectSO);
}
