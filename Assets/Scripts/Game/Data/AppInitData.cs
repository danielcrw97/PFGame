using App;
using Data;
using JetBrains.Annotations;
using NUnit.Framework;
using PFGame.Data;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App
{
    [CreateAssetMenu(fileName = "AppInitData", menuName = "Scriptable Objects/App/AppInitData")]
    public class AppInitData : ScriptableObject
    {
        public GlobalSOInitObject GlobalSOInitObject;
        public GuidManagerContainer GuidManagerContainer;
        public LevelData PrototypeSceneData;
    }
}
