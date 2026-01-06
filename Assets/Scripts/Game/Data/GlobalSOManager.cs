using PFGame.Debug;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Data
{
    public static class GlobalSOManager
    {
        static Dictionary<Type, GlobalScriptableObject> _globalSOMap = new Dictionary<Type, GlobalScriptableObject>();

        public static void Init(List<GlobalScriptableObject> globalScriptableObjects)
        {
            foreach (GlobalScriptableObject obj in globalScriptableObjects)
            {
                if (!_globalSOMap.TryAdd(obj.GetType(), obj))
                {
                    GameLogger.LogError(string.Format("Could not add object {0} - Two instances of the same GlobalScriptableObject exist", obj.name));
                }
            }
        }

        public static T GetGlobalSO<T>() where T : GlobalScriptableObject
        {
            if (_globalSOMap.TryGetValue(typeof(T), out GlobalScriptableObject globalSO))
            {
                return (T)globalSO;
            }

            GameLogger.LogWarning(string.Format("GlobalSOManager::GetGlobalSO - No instance of Global SO {0}, must be added to GlobalSOContainer", typeof(T).Name));
            return null;
        }
    }
}
