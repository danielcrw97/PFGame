using Library;
using Sirenix.OdinInspector;
using System;
using System.ComponentModel;
using Unity.Collections;
using UnityEngine;

public abstract class GuidObjectSO : SerializedScriptableObject, ISerializationCallbackReceiver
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
}
