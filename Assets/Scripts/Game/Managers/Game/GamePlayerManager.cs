using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PFGame.Player
{
    public class GamePlayerManager : BaseGameManager
    {
        PlayerController _playerController;

        public override void Init()
        {
            base.Init();
        }

        public void SetCurrentPlayerController(PlayerController controller)
        {
            _playerController = controller;
        }

        public void ClearCurrentPlayerController()
        {
            _playerController = null;
        }

        public PlayerState GetCurrentPlayerState()
        {
            return _playerController.GetPlayerState();
        }

        public void SetPlayerState(PlayerState newState)
        {
            if (_playerController == null)
                return;

            _playerController.SetPlayerState(newState);
        }

        public override UniTask OnLoadLevel(LevelData levelData)
        {
            return UniTask.CompletedTask;
        }
    }
}
