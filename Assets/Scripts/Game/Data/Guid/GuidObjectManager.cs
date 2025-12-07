using Library;
using System;
using System.Collections.Generic;
using UnityEngine;

public class GuidObjectManager<T>
{
    // TODO dcrowe - Change to a contiguous structure like a flat hash map? 
    // Or even just a linear list with binary search 
    // Should compare options once we have a larger data set
    public readonly Dictionary<Guid, T> GuidObjectMap = new Dictionary<Guid, T>();

    public void AddGuidObject(Guid guid, T guidObject)
    {
#if UNITY_EDITOR
        Unity.Assertions.Assert.IsTrue(!GuidObjectMap.ContainsKey(guid), "GuidObjectManager::AddGuidObject - Duplicate guid in map!");
#endif

        GuidObjectMap.Add(guid, guidObject);
    }

    public bool TryGetGuidObject(Guid guid, out T guidObj)
    {
        if(guid == Guid.Empty)
        {
            Debug.LogWarning("GuidObjectManager::TryGetGuidObject - Passed in null guid");
            guidObj = default(T);
            return false;
        }

        return GuidObjectMap.TryGetValue(guid, out guidObj);
    }

    public T GetGuidObject(Guid guid)
    {
        return GuidObjectMap[guid];
    }
}
