using Pathfinding;
using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Equipment;
using PFGame.Weapon;

namespace PFGame.Combat
{
    public static class CombatHelpers
    {
        public static bool IsInEncounter(PFCharacter character)
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            return encounterManager.IsInEncounter(character);
        }

        public static CheckResult PerformWeaponAttackRoll(PFHero source, PFCharacter target, in WeaponData weaponData)
        {
            // Add weapon modifiers
            sbyte profBonus = source.CalculateProficiencyBonus(WeaponHelpers.GetProficiencyForWeapon(weaponData));
            sbyte attributeMod = source.GetAttributeModifier(WeaponHelpers.GetAttributeForWeapon(source, weaponData));

            sbyte baseModifier = (sbyte)(profBonus + attributeMod);

            return PerformAttackRoll(source, target, baseModifier, weaponData.WeaponTraits);
            
        }

        public static CheckResult PerformAttackRoll(PFCharacter source, PFCharacter target, sbyte attackBonus, WeaponTraits weaponTraits)
        {
            MAPLevel mapLevel = source.CombatComponent.GetMapLevel();
            sbyte mapModifier = GetModifierForMAP(mapLevel, weaponTraits.HasFlag(WeaponTraits.Agile));
            // TODO apply status modifiers to attack bonus

            sbyte finalModifier = (sbyte)(attackBonus + mapModifier);

            sbyte targetAC = target.GetCurrentAC();
            // TODO apply status modifiers to AC

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            return diceManager.RollCheck(finalModifier, targetAC);
        }

        public static sbyte GetModifierForMAP(MAPLevel mapLevel, bool isAgile)
        {
            switch(mapLevel)
            {
                case MAPLevel.None:
                    return 0;
                case MAPLevel.First:
                    return (sbyte)(isAgile ? -4 : -5);
                case MAPLevel.Second:
                    return (sbyte)(isAgile ? -8 : -10);
                default:
                    return 0;
            }
        }

        public static byte CalculateWeaponAttackBonus(PFCharacter source, in WeaponData weaponData)
        {
            byte bonus = 0;

            return bonus;
        }
    }
}
