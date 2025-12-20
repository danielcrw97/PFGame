using Library;
using PFGame.Debug;
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public abstract class BaseGuidObjectManager
{
    public abstract void InitGuidArray(int size);
}

public class GuidObjectManager<T> : BaseGuidObjectManager
{
    // TODO dcrowe - Change to a contiguous structure like a flat hash map? Also need to grab structs by ref to prevent copying!
    // Or even just a linear list with binary search 
    // Should compare options once we have a larger data set
    Dictionary<Guid, int> _guidObjectMap = new Dictionary<Guid, int>();
    T[] _guidObjectArray;
    int _currentIndex = 0;

    T _defaultValue;

    public void AddGuidObject(Guid guid, in T guidObject)
    {
#if UNITY_EDITOR
        Unity.Assertions.Assert.IsTrue(!_guidObjectMap.ContainsKey(guid), "GuidObjectManager::AddGuidObject - Duplicate guid in map!");
#endif

        if (_currentIndex >= _guidObjectArray.Length)
        {
            GameLogger.LogError(string.Format("GuidObjectManager::AddGuidObject - Trying to add guid objects to {0} over static capacity", GetType().Name));
        }

        _guidObjectArray[_currentIndex] = guidObject;
        _guidObjectMap.Add(guid, _currentIndex);

        ++_currentIndex;
    }

    public ref readonly T TryGetGuidObject(Guid guid, out bool wasSuccess)
    {
        wasSuccess = false;
        if (guid == Guid.Empty)
        {
            GameLogger.LogWarning(string.Format("GuidObjectManager::TryGetGuidObject - Passed in null guid to {0}", GetType().Name));
            return ref _defaultValue;
        }

        if(_guidObjectMap.TryGetValue(guid, out int guidObjIndex))
        {
            wasSuccess = true;
            return ref _guidObjectArray[guidObjIndex];
        }

        GameLogger.LogWarning(string.Format("GuidObjectManager::TryGetGuidObject - {0} is not a valid guid for this manager {1}", guid.ToString(), _defaultValue.GetType().Name));
        return ref _defaultValue;
    }

    public ref readonly T GetGuidObject(Guid guid)
    {
#if DEV_BUILD
        if(!_guidObjectMap.ContainsKey(guid))
        {
            GameLogger.LogError(string.Format("GuidObjectManager::GetGuidObject - {0} is not a valid guid for manager {1}", guid.ToString(), GetType().Name));
        }
#endif

        return ref _guidObjectArray[_guidObjectMap[guid]];
    }

    public void Clear()
    {
        _guidObjectMap.Clear();
    }

    public override void InitGuidArray(int size)
    {
        _guidObjectArray = new T[size];
        _guidObjectMap.EnsureCapacity(size);

        _defaultValue = default(T);
        _currentIndex = 0;
    }
}
