using System;
using Unity.Collections;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Character
{
    [Serializable]
    public struct PFCharacterData
    {
        public byte Speed;
        public ushort BaseHP;
        public sbyte Perception;
        public sbyte FortSave;
        public sbyte ReflexSave;
        public sbyte WillSave;
        public sbyte ArmorClass;
    }
}


