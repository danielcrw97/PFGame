using PFGame.Data;
using PFGame.Health;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Weapon
{
    public enum WeaponType
    {
        Melee,
        Ranged
    }

    public enum WeaponCategory
    {
        Simple,
        Martial,
        Advanced
    }

    public enum WeaponGroup
    {
        Brawling,
        Knife
    }

    public struct WeaponData
    {
        public string Name;

        public AssetReferenceGameObject WeaponPrefab;

        public WeaponType WeaponType;
        public WeaponGroup WeaponGroup;
        public WeaponCategory WeaponCategory;

        public DamageRoll BaseDamage;

        public WeaponTraits WeaponTraits;
    }
}
