using NUnit.Framework;
using PFGame.Animation;
using PFGame.Character;
using PFGame.Data;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using PFGame.Status;
using UnityEngine;

namespace PFGame.Combat
{
    public enum MAPLevel : sbyte
    {
        None,
        First,
        Second,
    }

    public class PFCombatComponent : MonoBehaviour
    {
        public event Action AddedToEncounterEvent;
        public event Action RemovedFromEncounterEvent;

        public event Action TurnStartEvent;
        public event Action TurnEndEvent;

        public event Action StartActionEvent;
        public event Action FinishedActionEvent;

        bool _inEncounter;
        byte _actionsRemaining;
        MAPLevel _mapLevel;

        PFCharacter _characterComp; 
        PFStatusComponent _statusComponent;

        public static readonly byte DefaultNumActions = 3;

        void Awake()
        {
            _characterComp = GetComponent<PFCharacter>();
        }
        

        void Update()
        {


        }

        public void OnAddedToEncounter()
        {
            _inEncounter = true;
            _actionsRemaining = 0;

            if (_characterComp.CharacterAnimator)
            {
                _characterComp.CharacterAnimator.SetInCombat(true);
            }

            AddedToEncounterEvent?.Invoke();
        }

        public void OnRemovedFromEncounter()
        {
            _inEncounter = false;

            if (_characterComp.CharacterAnimator)
            {
                _characterComp.CharacterAnimator.SetInCombat(false);
            }

            RemovedFromEncounterEvent?.Invoke();
        }

        public void OnTurnStart()
        {
            CalculateInitialActions();

            // Reset MAP
            _mapLevel = MAPLevel.None;

            if(TurnStartEvent != null)
            {
                TurnStartEvent.Invoke();
            }

            
        }

        public void OnTurnEnd()
        {
            if(TurnEndEvent != null)
            {
                TurnEndEvent.Invoke();
            }
        }

        public void OnStartAction(in ActionData actionData)
        {
            if(StartActionEvent != null)
            {
                StartActionEvent.Invoke();
            }
        }

        public void OnFinishedAction(in ActionData actionData)
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(!encounterManager.IsEncounterActive())
            {
                CalculateInitialActions();
            }

            if(FinishedActionEvent != null)
            {
                FinishedActionEvent.Invoke();
            }
        }

        public void SpendActions(byte actionCost)
        {
            if (!_inEncounter)
                return;

            _actionsRemaining = (byte)(actionCost >= _actionsRemaining ? 0 : _actionsRemaining - actionCost);
        }

        public void AddToMAP(bool addDouble)
        {
            if (_mapLevel == MAPLevel.Second)
                return;

            if (addDouble)
            {
                _mapLevel = MAPLevel.Second;
                return;
            }

            _mapLevel = (MAPLevel)((sbyte)_mapLevel + 1);
        }

        public MAPLevel GetMapLevel()
        {
            return _mapLevel;
        }

        public byte GetRemainingActions()
        {
            return _actionsRemaining;
        }

        public void StartTurn()
        {
            CalculateInitialActions();
        }

        public PFCharacter GetClosestEncounterEnemy()
        {
            PFCharacter closestEnemy = null;
            float minDistToEnemySq = float.MaxValue;

            if (_inEncounter)
            {
                GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
                List<EncounterParticipant> participants = encounterManager.GetParticipants();

                foreach(EncounterParticipant participant in participants)
                {
                    if (!participant.Character)
                        continue;

                    Relationship participantRelationship = participant.Character.RelationshipComponent.GetRelationshipToCharacter(_characterComp);
                    if (participantRelationship == Relationship.Enemy)
                    {
                        float sqrDist = (transform.position - participant.Character.transform.position).sqrMagnitude;
                        if(sqrDist < minDistToEnemySq)
                        {
                            closestEnemy = participant.Character;
                            minDistToEnemySq = sqrDist;
                        }
                    }
                }
            }

            return closestEnemy;
        }
        

        public bool GetCanAct()
        {
            //check if this character can act
            if (TryGetComponent(out PFStatusComponent statusComponent))
            {
                return
                    !statusComponent.HasStatus(PFConstants.s_DyingStatusGuid) &&
                    !statusComponent.HasStatus(PFConstants.s_UnconsciousStatusGuid);

            }

            return false;
        }

        void OnDestroy()
        {
            AddedToEncounterEvent = null;
            RemovedFromEncounterEvent = null;
            TurnStartEvent = null;
            TurnEndEvent = null;
            FinishedActionEvent = null;
        }

        // TODO - Handle extra actions through things like haste etc.
        void CalculateInitialActions()
        {
            _actionsRemaining = DefaultNumActions;
        }
    }
}
