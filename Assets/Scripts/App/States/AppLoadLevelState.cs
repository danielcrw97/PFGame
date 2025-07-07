using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App
{
    public class AppLoadLevelState : AppState
    {
        LevelData _levelData;
        public AppLoadLevelState(LevelData levelData)
        {
            _levelData = levelData;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            LoadLevel().Forget();
        }

        async UniTask LoadLevel()
        {
            await Addressables.LoadSceneAsync(_levelData.SceneRef);

            await GameManagerMap.OnLoadLevel(_levelData);

            SwitchToState(new AppInGameState(_levelData));
        }
    }
}
