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

        public static PFModifier GetModifierForMAP(MAPLevel mapLevel, bool isAgile)
        {
            sbyte mapAmount = (sbyte)(mapLevel == MAPLevel.None ? 0 :
                mapLevel == MAPLevel.First ? (isAgile ? -4 : -5) :
                isAgile ? -8 : -10);

            PFModifier mapModifier = new PFModifier
            {
                ModifierAmount = mapAmount,
                ModifierType = ModifierType.Untyped,
                ValidityFlags = ModifierValidityFlags.Attack
            };

            return mapModifier;
        }

        public static byte CalculateWeaponAttackBonus(PFCharacter source, in WeaponData weaponData)
        {
            byte bonus = 0;

            return bonus;
        }
    }
}
