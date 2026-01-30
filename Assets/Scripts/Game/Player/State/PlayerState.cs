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

    public abstract class PlayerState : FSMState
    {
        public virtual bool ShouldHideHUD()
        {
            return false;
        }

        public virtual int GetDisplayedActionCost()
        {
            return 0;
        }

        public abstract PlayerStateType GetStateType();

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
