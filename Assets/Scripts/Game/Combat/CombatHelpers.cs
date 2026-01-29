using Data;
using HighlightPlus;
using NUnit.Framework;
using Pathfinding;
using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Equipment;
using PFGame.Navigation;
using PFGame.Weapon;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Combat
{
    public static class CombatHelpers
    {
        static RaycastHit[] s_FlankingPool = new RaycastHit[8];
        public static bool IsInEncounter(PFCharacter character)
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            return encounterManager.IsInEncounter(character);
        }

        public static void AddOffGuardModifiers(ref ModifierBlock modifierBlock, ModifierValidityFlags modifierValidityFLags)
        {
            if (!modifierValidityFLags.HasFlag(ModifierValidityFlags.AC))
                return;

            ref readonly StatusData offGuardData = ref GuidManagerMap.StatusManager.GetGuidObject(PFConstants.s_OffGuardGuid);
            modifierBlock.TryAddModifierToBlock(PFConstants.s_OffGuardModifier, offGuardData.Name, modifierValidityFLags);
        }

        public static bool IsTargetOffGuardToSource(PFCharacter source, PFCharacter target, bool meleeAttack = false)
        {
            if (source == target)
                return false;

            if (target.StatusComponent.HasStatus(PFConstants.s_OffGuardGuid))
                return true;

            if (meleeAttack && IsCharacterFlankingTarget(source, target))
                return true;

            return false;
        }

        public static bool IsCharacterFlankingTarget(PFCharacter source, PFCharacter target)
        {
            if (!IsCharacterValidForFlanking(source))
                return false;

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            List<EncounterParticipant> encounterParticipants = encounterManager.GetParticipants();

            foreach(EncounterParticipant participant in encounterParticipants)
            {
                if (participant.Character.RelationshipComponent.GetRelationshipToCharacter(source) < Relationship.Ally)
                    continue;

                if (!IsCharacterValidForFlanking(participant.Character))
                    continue;

                int meleeReach = GetMeleeReach(participant.Character);
                float meleeWorldReach = NavigationHelpers.ConvertPFDistanceToRangeDistance(meleeReach);

                Vector3 participantDirToTarget = target.transform.position - participant.Character.transform.position;
                if (participantDirToTarget.sqrMagnitude > (meleeWorldReach * meleeWorldReach))
                    continue;

                Vector3 sourcePos = source.GetPosHalfwayUpCharacter();
                Vector3 allyPos = participant.Character.GetPosHalfwayUpCharacter();

                Vector3 dirToAlly = allyPos - sourcePos;
                float distToAlly = dirToAlly.magnitude;
                dirToAlly.Normalize();

                GlobalPhysicsData physicsData = GlobalSOManager.GetGlobalSO<GlobalPhysicsData>();

                Ray flankingRay = new Ray(sourcePos, dirToAlly);
                int numResults = Physics.RaycastNonAlloc(flankingRay, s_FlankingPool, distToAlly, physicsData.CharacterLayer, QueryTriggerInteraction.Collide);

                for(int i = 0; i < numResults; ++i)
                {
                    RaycastHit hit = s_FlankingPool[i];
                    if(hit.collider.gameObject == target.gameObject)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static int GetMeleeReach(PFCharacter character)
        {
            // TODO - Account for reach melee weapons etc
            return 5;
        }

        public static bool IsCharacterValidForFlanking(PFCharacter character)
        {
            if(character.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipment))
            {
                // TODO - Check for melee weapon!
                return true;
            }
            else
            {
                // TODO - Mark NPCs as using melee!
                return true;
            }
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

            character.PassiveComponent.AddPassiveModifiers(ref checkModifierBlock, validityFlags, false);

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
