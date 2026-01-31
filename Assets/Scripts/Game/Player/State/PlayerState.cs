using Library.FSM;
using PFGame.Combat;
using PFGame.Party;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Player
{
    public enum PlayerStateType
    {
        Default,
        Encounter,
        SelectSingleTarget,
        WaitForAction,
        WaitForTurn,
        SelectMultiTarget,
        SelectDirection,
    }

    public struct PlayerUIModel
    {
        public bool HideCharacterHUD;

        // Target selection
        public List<TargetSelectionDisplayParams> DisplayTargets;
        public bool HasInvalidTarget;
        public bool IsAttack;
    }

    public abstract class PlayerState : FSMState
    {
        public abstract PlayerStateType GetStateType();

        public abstract PlayerUIModel GetUIModel();

        protected void ReturnToDefaultState()
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.IsEncounterActive())
            {
                playerManager.SetPlayerState(new PlayerEncounterState());
            }
            else
            {
                playerManager.SetPlayerState(new PlayerDefaultState());
            }
        }
    }
}
