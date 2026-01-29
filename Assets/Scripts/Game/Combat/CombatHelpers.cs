using Data;
using HighlightPlus;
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

        public static bool IsCharacterOffGuardToSource(PFCharacter character, PFCharacter target)
        {
            return false;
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

        public static sbyte MakeInitativeRoll(PFCharacter character)
        {
            PFCheck initativeCheck = new PFCheck
            {
                CheckProficiency = PFProficiency.Perception,
                DCProficiency = PFProficiency.None,
                CharacterToPerformCheck = ContextualCharacterEnum.Source
            };

            PFActionContext actionContext = new PFActionContext
            {
                Source = character
            };

            PFProficiency initativeProficiency = PFProficiency.Perception;

            sbyte baseBonus = character.CalculateProficiencyBonus(initativeProficiency, PFAttribute.INVALID);

            ModifierValidityFlags validityFlags = ModifierValidityFlags.Check;
            PFModifier.AddValidityFlagsFromProficiency(initativeProficiency, ref validityFlags);

            ModifierBlock checkModifierBlock = new ModifierBlock();

            character.StatusComponent.AddStatusModifiers(ref checkModifierBlock, validityFlags);

            sbyte finalBonus = checkModifierBlock.GetResultFromModifiers(baseBonus);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            DiceRoll initativeDice = new DiceRoll
            {
                DiceType = DiceType.D20,
                NumDice = 1,
                Bonus = finalBonus
            };

            int initativeRoll = diceManager.RollDice(initativeDice, out int o_number);

            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(character.GetPosAtTopOfCharacter(), string.Format("Initative - {0}", initativeRoll), character.transform);

            return (sbyte)initativeRoll;
        }

        public static byte CalculateWeaponAttackBonus(PFCharacter source, in WeaponData weaponData)
        {
            byte bonus = 0;

            return bonus;
        }
    }
}
