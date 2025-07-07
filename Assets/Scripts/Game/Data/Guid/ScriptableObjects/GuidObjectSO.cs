using Library;
using System;
using System.ComponentModel;
using Unity.Collections;
using UnityEngine;

public abstract class GuidObjectSO : ScriptableObject, ISerializationCallbackReceiver
{
    public SGuid Guid;

    void Awake()
    {
        GenerateGuidIfNull();
    }

    void OnValidate()
    {
        GenerateGuidIfNull();
    }

    void GenerateGuidIfNull()
    {
        if (Guid == SGuid.NullGuid)
        {
            Guid = SGuid.Generate();
        }
    }

    public void OnBeforeSerialize()
    {
        Debug.Log("Deserialized Object!");
    }

    public void OnAfterDeserialize()
    {
    }
}
