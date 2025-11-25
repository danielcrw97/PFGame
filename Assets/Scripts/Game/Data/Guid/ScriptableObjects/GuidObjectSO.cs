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

#if UNITY_EDITOR
    void OnValidate()
    {
        GenerateGuidIfNull();
        UnityEditor.EditorUtility.SetDirty(this);
    }

    void GenerateGuidIfNull()
    {
        if (Guid == SGuid.NullGuid)
        {
            Guid = SGuid.Generate();
        }
    }
#endif
}
