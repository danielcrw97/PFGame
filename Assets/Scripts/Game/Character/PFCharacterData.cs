using System;
using Unity.Collections;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace PFGame.Character
{
    [Serializable]
    public struct PFCharacterData
    {
        public LocalizedString Name;

        public sbyte Level;
        public sbyte Speed;
        public sbyte Perception;
        public sbyte FortSave;
        public sbyte ReflexSave;
        public sbyte WillSave;
        public sbyte ArmorClass;

        public short BaseHP;
    }
}


