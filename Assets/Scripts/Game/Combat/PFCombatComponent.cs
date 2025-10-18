using System;
using UnityEngine;

namespace PFGame.Combat
{
    public class PFCombatComponent : MonoBehaviour
    {
        public event Action AddedToEncounterEvent;
        public event Action RemovedFromEncounterEvent;
        public event Action TurnStartEvent;

        bool _inEncounter;

        byte _actionsRemaining;

        const byte _numInitialActions = 3;

        public void OnAddedToEncounter()
        {
            _inEncounter = true;
            AddedToEncounterEvent.Invoke();
        }

        public void OnRemovedFromEncounter()
        {
            _inEncounter = false;
            RemovedFromEncounterEvent.Invoke();
        }

        public void OnTurnStart()
        {
            CalculateInitialActions();
            TurnStartEvent.Invoke();
        }

        public void SpendActions(byte actionCost)
        {
            actionCost = (byte)(actionCost >= _actionsRemaining ? 0 : _actionsRemaining - actionCost);
        }

        public byte GetRemainingActions()
        {
            return _actionsRemaining;
        }

        void OnDestroy()
        {
            AddedToEncounterEvent = null;
            RemovedFromEncounterEvent = null;
        }

        // TODO - Handle extra actions through things like haste etc.
        void CalculateInitialActions()
        {
            _actionsRemaining = 3;
        }
    }
}
