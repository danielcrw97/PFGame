using PFGame.Player;
using PFGame.UI.Controller;
using PFGame.UI.View;
using UnityEngine;

namespace App
{
    public class AppInGameState : AppState
    {
        PlayerController _playerController;
        MainHUDController _hudController;
        LevelData _levelData;

        public AppInGameState(LevelData levelData)
        {
            _playerController = new PlayerController();

            MainHUDView hudView = GameObject.FindFirstObjectByType<MainHUDView>();
            _hudController = new MainHUDController(hudView);

            _levelData = levelData;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _playerController.Init();

            _hudController.Init();
        }

        public override void Process()
        {
            base.Process();

            GameManagerMap.UpdateManagers();
            _playerController.Process();

            _hudController.Process();
        }

        public override void LateProcess()
        {
            base.LateProcess();

            _hudController.LateProcess();
        }

        // TODO - Unload level code
        public override void OnExit()
        {
            base.OnExit();

            _hudController.Cleanup();

            _playerController.Cleanup();
        }
    }
}
