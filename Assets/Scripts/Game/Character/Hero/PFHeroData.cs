using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Character
{
    public enum HeroClass
    {
        Fighter,
    }

    public struct PFHeroData
    {
        public HeroClass Class;
        public Sprite MediumImage;
    }
}
