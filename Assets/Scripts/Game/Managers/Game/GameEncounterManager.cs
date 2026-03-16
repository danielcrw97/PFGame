using HighlightPlus;
using Pathfinding;
using PFGame.AI;
using PFGame.Character;
using PFGame.Debug;
using PFGame.Party;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace PFGame.Combat
{
    public struct EncounterParticipant
    {
        public PFCharacter Character;
        public sbyte Initative; 
    }

    public class GameEncounterManager : BaseGameManager
    {
        HighlightEffect _moveableAreaVisualisation;

        // TODO dcrowe - Possibly change this to use character GUIDS instead for saving
        HashSet<int> _participants = new HashSet<int>();
        bool _activeEncounter;

        List<EncounterParticipant> _orderedParticipants = new List<EncounterParticipant>();
        int _activeParticipantIndex;

        public event Action EncounterStartedEvent;
        public event Action EncounterStoppedEvent;

        public override void PostLoad()
        {
            base.PostLoad();
        }

        public override void Process()
        {
            base.Process();
        }

        public void StartPartyEncounterWithParticipants(List<PFCharacter> participants)
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            foreach(PFCharacter partyChar in partyManager.GetPartyMembers())
            {
                AddParticipant(partyChar);
            }

            foreach (PFCharacter character in participants)
            {
                AddParticipant(character);
            }

            TryTriggerEncounter();
        }

        public void AddParticipant(PFCharacter participant)
        {
            if (!CanAddToEncounter(participant))
                return;

            sbyte initativeRoll = CombatHelpers.MakeInitativeRoll(participant);
            AddParticipant(participant, initativeRoll);
        }

        public void AddParticipant(PFCharacter participant, sbyte initative)
        {
            if (IsInEncounter(participant))
                return;

            if (participant.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.OnAddedToEncounter();
            }
            else
            {
                GameLogger.LogError("GameEncounterManager::AddParticipant - Tried to add character without combat component to encounter.");
            }

            EncounterParticipant encounterParticipant = new EncounterParticipant
            {
                Character = participant,
                Initative = initative
            };

            _orderedParticipants.Add(encounterParticipant);

            _orderedParticipants.Sort((EncounterParticipant a, EncounterParticipant b) => {
                if(a.Initative == b.Initative)
                {
                    bool isAPlayer = a.Character is PFHero;
                    bool isBPlayer = b.Character is PFHero;

                    if(isBPlayer && !isAPlayer)
                    {
                        return 1;
                    }

                    return -1;
                }

                return b.Initative - a.Initative;
            });

            _participants.Add(participant.GetInstanceID());
        }

        public void RemoveParticipant(PFCharacter participant)
        {
            for(int i = 0; i < _orderedParticipants.Count; ++i)
            {
                EncounterParticipant encounterParticipant = _orderedParticipants[i];
                if(encounterParticipant.Character == participant)
                {
                    _orderedParticipants.RemoveAt(i);
                    break;
                }
            }

            _participants.Remove(participant.GetInstanceID());

            participant.CombatComponent.OnRemovedFromEncounter();

            if(CheckEncounterCanEnd())
            {
                EndEncounter();
            }
        }

        public PFCharacter GetNearestEnemy(PFCharacter character)
        {
            RelationshipComponent characterRelationship = character.RelationshipComponent;
            if (!characterRelationship)
                return null;

            PFCharacter closestEnemy = null;
            float closestDistSq = float.MaxValue;
            foreach(EncounterParticipant encounterParticipant in _orderedParticipants)
            {
                if(encounterParticipant.Character.RelationshipComponent != null && 
                    encounterParticipant.Character.RelationshipComponent.GetRelationshipToCharacter(character) == Relationship.Enemy)
                {
                    float distanceToEnemySq = (encounterParticipant.Character.transform.position - character.transform.position).sqrMagnitude;
                    if(distanceToEnemySq < closestDistSq)
                    {
                        closestEnemy = encounterParticipant.Character;
                        closestDistSq = distanceToEnemySq;
                    }
                }
            }

            return closestEnemy;
        }

        bool CanAddToEncounter(PFCharacter character)
        {
            if (_participants.Contains(character.GetInstanceID()))
                return false;

            if (character.HealthComponent && character.HealthComponent.IsDead())
                return false;

            return true;
        }

        bool CheckEncounterCanEnd()
        {
            foreach(EncounterParticipant participant in _orderedParticipants)
            {
                if (participant.Character.RelationshipComponent.GetPartyRelationship() == Relationship.Enemy)
                    return false;
            }

            return true;
        }


        void TryTriggerEncounter()
        {
            if (_activeEncounter)
                return;

            // If no participants don't start
            if (_participants.Count == 0)
                return;

            if(CheckEncounterCanEnd())
            {
                _participants.Clear();
                _orderedParticipants.Clear();
                return;
            }

            _activeEncounter = true;
            _activeParticipantIndex = 0;

            BeginNewTurn();
        }

        public List<EncounterParticipant> GetParticipants()
        {
            return _orderedParticipants;
        }

        public void EndCurrentTurn()
        {
            if (!_activeEncounter)
                return;

            PFCharacter activeCharacter = GetActiveCharacter();
            if(activeCharacter && activeCharacter.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.OnTurnEnd();
            }

            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.ClearPartyControl();

            _activeParticipantIndex = (_activeParticipantIndex + 1) % _orderedParticipants.Count;

            BeginNewTurn();
        }

        public void EndEncounter()
        {
            foreach(EncounterParticipant participant in _orderedParticipants)
            {
                participant.Character.CombatComponent.OnRemovedFromEncounter();
            }

            GameGridVisualsManager gridVisualsManager = GameManagerMap.GetManager<GameGridVisualsManager>();
            gridVisualsManager.ClearMovableAreaVisuals();
            gridVisualsManager.ClearMoveTarget();

            _activeEncounter = false;
            _activeParticipantIndex = 0;
            _participants.Clear();
            _orderedParticipants.Clear();
        }

        public bool IsInEncounter(PFCharacter character)
        {
            return _participants.Contains(character.GetInstanceID());
        }

        public bool IsEncounterActive()
        {
            return _activeEncounter;
        }

        public bool IsPlayersTurn()
        {
            PFCharacter character = GetActiveCharacter();
            return character != null && character is PFHero;
        }
        
        public int GetActiveParticipantIndex()
        {
            return _activeParticipantIndex;
        }

        public void SetParticipantRoundIndex(int index, PFCharacter participant)
        {
            // update the active participant index after the move
            int oldIndex = _orderedParticipants.FindIndex(x => x.Character == participant);
            if (oldIndex > _activeParticipantIndex && index <= _activeParticipantIndex)
            {
                _activeParticipantIndex++;
            }
            else if (oldIndex < _activeParticipantIndex && index > _activeParticipantIndex)
            {
                _activeParticipantIndex--;
            }
            // place the participant at the given index in the ordered list
            EncounterParticipant encounterParticipant = _orderedParticipants[oldIndex];
            _orderedParticipants.Insert(index, encounterParticipant);
            if (oldIndex >= index)
            {
                oldIndex++;
            }
            _orderedParticipants.RemoveAt(oldIndex);
        }

        public PFCharacter GetActiveCharacter()
        {
            if (_activeParticipantIndex >= 0 && _activeParticipantIndex < _orderedParticipants.Count)
            {
                return _orderedParticipants[_activeParticipantIndex].Character;
            }

            return null;
        }

        void BeginNewTurn()
        {
            PFCharacter activeCharacter = GetActiveCharacter();
            if (!activeCharacter)
            {
                Unity.Assertions.Assert.IsTrue(false, "GameEncounterManager::BeginNewTurn - No active character for new turn.");
                EndEncounter();
                return;
            }

            if (activeCharacter.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                // let the turn start event fire
                combatComp.OnTurnStart();
                // but only begin turn task if able to act
                if (!combatComp.GetCanAct())
                {
                    UnityEngine.Debug.Log("GameEncounterManager::BeginNewTurn - Active character cannot act, ending turn immediately.");
                    EndCurrentTurn();
                    return;
                }
            }

            if ((activeCharacter is PFNPC) && activeCharacter.TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComp))
            {
                taskComp.SetNewTask(new NPCTurnTask(activeCharacter));
            }
        }
    }
}
