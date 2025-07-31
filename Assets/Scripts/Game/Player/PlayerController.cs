using Library.FSM;
using UnityEngine;

namespace PFGame.Player
{
    public class PlayerController
    {
        FiniteStateMachine<PlayerState> _playerFSM = new FiniteStateMachine<PlayerState>();

        public void Init()
        {
            _playerFSM.PushState(new PlayerDefaultState());

            // Initialise this on the player manager so we can access/change the player state from anywhere
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            playerManager.SetCurrentPlayerController(this);
        }

        public void Process()
        {
            if(!_playerFSM.HasStates())
            {
                _playerFSM.PushState(new PlayerDefaultState());
            }

            _playerFSM.UpdateStates();
        }

        public void Cleanup()
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            playerManager.ClearCurrentPlayerController();

            _playerFSM.Cleanup();
        }

        public void SetPlayerState(PlayerState state)
        {
            _playerFSM.Cleanup();
            _playerFSM.PushState(state);
        }
        
        public PlayerState GetPlayerState()
        {
            return _playerFSM.GetTopState();
        }
    }
}
