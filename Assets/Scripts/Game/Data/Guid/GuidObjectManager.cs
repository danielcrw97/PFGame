using Library;
using System.Collections.Generic;
using UnityEngine;

public class GuidObjectManager<T>
{
    public readonly Dictionary<SGuid, T> GuidObjectMap = new Dictionary<SGuid, T>();

    public void AddGuidObject(SGuid guid, T guidObject)
    {
#if UNITY_EDITOR
        Unity.Assertions.Assert.IsTrue(!GuidObjectMap.ContainsKey(guid), "GuidObjectManager::AddGuidObject - Duplicate guid in map!");
#endif

        GuidObjectMap.Add(guid, guidObject);
    }

    public bool TryGetGuidObject(SGuid guid, out T guidObj)
    {
        return GuidObjectMap.TryGetValue(guid, out guidObj);
    }

    public T GetGuidObject(SGuid guid)
    {
        return GuidObjectMap[guid];
    }
}
