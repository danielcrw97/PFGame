using Library.FSM;
using PFGame.Party;
using UnityEngine;

namespace PFGame.Player
{
    public class PlayerState : FSMState
    {
        public virtual bool ShouldHideHUD()
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            return partyManager.HasControlledPartyMember();
        }

        protected void ReturnToDefaultState()
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            playerManager.SetPlayerState(new PlayerDefaultState());
        }
    }
}
