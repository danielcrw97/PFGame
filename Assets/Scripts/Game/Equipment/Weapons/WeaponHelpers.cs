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

        public static AttributeScore GetAttributeForWeapon(PFHero hero, in WeaponData weaponData)
        {
            if(weaponData.WeaponType == WeaponType.Ranged)
            {
                return AttributeScore.Dexterity;
            }

            if(weaponData.WeaponTraits.HasFlag(WeaponTraits.Finesse) && hero.GetAttributeModifier(AttributeScore.Dexterity) >= hero.GetAttributeModifier(AttributeScore.Strength))
            {
                return AttributeScore.Dexterity;
            }

            return AttributeScore.Strength;
        }
    }
}
