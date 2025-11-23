using Cysharp.Threading.Tasks;
using Data;
using Library.FSM;
using PFGame.Data;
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

            GuidManagerMap.ResetManagers();

            // Load static guid data
            InitData.GuidManagerContainer.LoadGuidData();
            
            // Init global SO data
            GlobalSOManager.Init(InitData.GlobalSOInitObject.GlobalSOList);

            GlobalCursorData globalCursorData = GlobalSOManager.GetGlobalSO<GlobalCursorData>();
            Cursor.SetCursor(globalCursorData.DefaultCursor.CursorSprite, globalCursorData.DefaultCursor.CursorHotspot, CursorMode.ForceSoftware);

            _appFSM.PushState(new AppLoadLevelState(InitData.PrototypeSceneData));

            // Make sure we do this after load!
            // Makes sure we aren't holding onto references to all the guid objects etc that we needed to init the app!
            InitData = null;
        }

        void Start()
        {
            // Init game managers
            GameManagerMap.InitManagers();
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
