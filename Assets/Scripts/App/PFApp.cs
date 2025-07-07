using Cysharp.Threading.Tasks;
using Data;
using Library.FSM;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App
{
    public class PFApp : MonoBehaviour
    {
        FiniteStateMachine<AppState> _appFSM = new FiniteStateMachine<AppState>();
        UniTask _appInitTask;

        public AppInitData InitData;

        void Awake()
        {
            // Keep around the app as it controls the flow of the game
            DontDestroyOnLoad(gameObject);

            _appInitTask = InitApp();
        }

        async UniTask InitApp()
        {
            await Addressables.InitializeAsync(true);
            
            // Init global SO data
            GlobalSOManager.Init(InitData.GlobalSOInitObject.GlobalSOList);

            GameManagerMap.InitManagers();

            _appFSM.PushState(new AppLoadLevelState(InitData.PrototypeSceneData));

            // Make sure we do this after load!
            // Makes sure we aren't holding onto references to all the guid objects etc that we needed to init the app!
            InitData = null;
        }

        void Update()
        {
            if (_appInitTask.Status != UniTaskStatus.Succeeded)
                return;

            _appFSM.UpdateStates();
        }

        void LateUpdate()
        {
            _appFSM.LateUpdateStates();
        }

        void OnDestroy()
        {
            _appFSM.Cleanup();
        }
    }
}
