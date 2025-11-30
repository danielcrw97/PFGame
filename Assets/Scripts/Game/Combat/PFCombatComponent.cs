using PFGame.Animation;
using PFGame.Data;
using System;
using UnityEngine;

namespace PFGame.Combat
{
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
        byte _attacksPerformed;

        public static readonly byte DefaultNumActions = 3;

        public void OnAddedToEncounter()
        {
            _inEncounter = true;
            _actionsRemaining = 0;

            if(TryGetComponent<CharacterAnimator>(out CharacterAnimator characterAnimator))
            {
                characterAnimator.SetInCombat(true);
            }

            AddedToEncounterEvent?.Invoke();
        }

        public void OnRemovedFromEncounter()
        {
            _inEncounter = false;

            if (TryGetComponent<CharacterAnimator>(out CharacterAnimator characterAnimator))
            {
                characterAnimator.SetInCombat(false);
            }

            RemovedFromEncounterEvent?.Invoke();
        }

        public void OnTurnStart()
        {
            CalculateInitialActions();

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

        public void AddToMAP(byte numAttacks)
        {
            _attacksPerformed += numAttacks;
        }

        public void PerformedAttack()
        {
            _attacksPerformed++;
        }

        public byte GetRemainingActions()
        {
            return _actionsRemaining;
        }

        public void StartTurn()
        {
            CalculateInitialActions();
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

            _attacksPerformed = 0;
        }
    }
}
