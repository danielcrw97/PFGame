using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Build.Pipeline;
using UnityEngine;
using UnityEngine.ResourceManagement.Util;

namespace Data
{
    [CreateAssetMenu(fileName = "GlobalSOInitObject", menuName = "Scriptable Objects/App/GlobalSOInitObject")]
    public class GlobalSOInitObject : ScriptableObject
    {
        public List<GlobalScriptableObject> GlobalSOList;
    }
}
