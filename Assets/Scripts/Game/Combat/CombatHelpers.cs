using Pathfinding;
using PFGame.Character;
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

            sbyte finalModifier = (sbyte)(profBonus + attributeMod);

            return PerformAttackRoll(source, target, finalModifier);
            
        }

        public static CheckResult PerformAttackRoll(PFCharacter source, PFCharacter target, sbyte attackBonus)
        {
            sbyte targetAC = target.GetCurrentAC();

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            return diceManager.RollCheck(attackBonus, targetAC);
        }

        public static byte CalculateWeaponAttackBonus(PFCharacter source, in WeaponData weaponData)
        {
            byte bonus = 0;

            return bonus;
        }
    }
}
