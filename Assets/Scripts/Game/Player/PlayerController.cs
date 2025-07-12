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
        }

        public void Process()
        {
            _playerFSM.UpdateStates();
        }

        public void Cleanup()
        {
            _playerFSM.Cleanup();
        }
    }
}
