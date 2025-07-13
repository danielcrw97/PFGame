using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Character
{
    public enum HeroClass
    {
        Fighter,
    }

    [Serializable]
    public struct PFHeroData
    {
        public HeroClass Class;

        public Sprite MediumImage;
    }
}
