using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Character
{
    public enum HeroClass
    {
        Fighter,
    }

    public struct AttributeBonuses
    {
        public sbyte Strength;
        public sbyte Dexterity;
        public sbyte Constitution;
        public sbyte Intelligence;
        public sbyte Wisdom;
        public sbyte Charisma;
    }

    public struct PFHeroData
    {
        public HeroClass Class;
        public Dictionary<PFProficiency, PFProficiencyRank> Proficiencies;
        public AttributeBonuses AttributeBonuses;

        [Header("UI")]
        public AssetReferenceT<Sprite> MediumImage;
    }
}
