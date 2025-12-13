using PFGame.Character;
using PFGame.Data;
using PFGame.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Equipment
{
    public static class WeaponHelpers
    {
        public static PFProficiency GetProficiencyForWeapon(in WeaponData weaponData)
        {
            switch(weaponData.WeaponCategory)
            {
                case WeaponCategory.Simple:
                    return PFProficiency.SimpleWeapons;
                case WeaponCategory.Martial:
                    return PFProficiency.MartialWeapons;
                case WeaponCategory.Advanced:
                    return PFProficiency.AdvancedWeapons;
            }

            return PFProficiency.SimpleWeapons;
        }

        public static PFAttribute GetAttributeForWeapon(PFHero hero, in WeaponData weaponData)
        {
            if(weaponData.WeaponType == WeaponType.Ranged)
            {
                return PFAttribute.Dexterity;
            }

            if(weaponData.WeaponTraits.HasFlag(WeaponTraits.Finesse) && hero.GetAttributeModifier(PFAttribute.Dexterity) >= hero.GetAttributeModifier(PFAttribute.Strength))
            {
                return PFAttribute.Dexterity;
            }

            return PFAttribute.Strength;
        }
    }
}
