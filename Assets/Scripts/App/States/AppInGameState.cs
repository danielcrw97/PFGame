using PFGame.Player;
using UnityEngine;

namespace App
{
    public class AppInGameState : AppState
    {
        PlayerController _controller;
        LevelData _levelData;

        public AppInGameState(LevelData levelData)
        {
            _controller = new PlayerController();
            _levelData = levelData;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _controller.Init();
        }

        public override void Process()
        {
            base.Process();

            GameManagerMap.UpdateManagers();
            _controller.Process();
        }

        // TODO - Unload level code
        public override void OnExit()
        {
            base.OnExit();

            _controller.Cleanup();
        }
    }
}
