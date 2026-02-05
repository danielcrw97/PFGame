using System;
using PFGame.Data;
using Unity.Collections;
using Unity.Properties;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace PFGame.Character
{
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
        
        public MonsterTraits MonsterTraits;
    }
}


