using NUnit.Framework;
using Pathfinding;
using PFGame.Character;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

namespace PFGame.Combat
{
    struct EncounterParticipant
    {
        public PFCharacter Character;
        public short Initative; 
    }

    public class GameEncounterManager : BaseGameManager
    {
        // TODO dcrowe - Possibly change this to use instance ID's instead
        HashSet<PFCharacter> _participants = new HashSet<PFCharacter>();
        bool _activeEncounter;

        HashSet<uint> _blockedNodesForPlacement = new HashSet<uint>();

        public override void PostLoad()
        {
            base.PostLoad();

            // TODO dcrowe - hack to test out combat!
            GameCharacterManager characterManager = GameManagerMap.GetManager<GameCharacterManager>();
            PFCharacter[] characters = characterManager.GetCharacters();
            foreach(PFCharacter character in characters)
            {
                AddParticipant(character);
            }

            _activeEncounter = true;
            
        }

        public override void Process()
        {
            base.Process();


        }

        public void AddParticipant(PFCharacter participant)
        {
            if (participant.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.OnAddedToEncounter();
            }
            else
            {
                Debug.LogError("GameEncounterManager::AddParticipant - Tried to add character without combat component to encounter.");
            }
            if(participant.TryGetComponent<NavigationComponent>(out NavigationComponent navComp))
            {
                navComp.SnapToCombatGrid(_blockedNodesForPlacement);
            }

            _participants.Add(participant);
        }

        public void RemoveParticipant(PFCharacter participant)
        {
            _participants.Remove(participant);
        }


        public void TriggerEncounter(PFCharacter initialEnemy)
        {
            _activeEncounter = true;
        }

        public HashSet<uint> GetBlockedNodesForPlacement()
        {
            return _blockedNodesForPlacement;
        }

        public void EndEncounter()
        {
            _activeEncounter = false;
            _participants.Clear();
            _blockedNodesForPlacement.Clear();
        }

        public bool IsInEncounter(PFCharacter character)
        {
            return _participants.Contains(character);
        }
    }
}
