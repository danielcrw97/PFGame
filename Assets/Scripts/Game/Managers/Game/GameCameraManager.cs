using Cysharp.Threading.Tasks;
using Data;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

namespace PFGame.PFCamera
{
    public class GameCameraManager : BaseGameManager
    {
        UnityEngine.Camera _mainCamera;
        CinemachineBrain _mainCameraBrain;

        IsometricCameraTarget _cameraTarget;

        public override async UniTask OnLoadLevel(LevelData levelData)
        {
            GlobalCameraData cameraData = GlobalSOManager.GetGlobalSO<GlobalCameraData>();
            Unity.Assertions.Assert.IsNotNull(cameraData);

            GameObject mainCameraBrain = await cameraData.MainCameraBrain.InstantiateAsync();
            _mainCamera = mainCameraBrain.GetComponent<UnityEngine.Camera>();
            _mainCameraBrain = mainCameraBrain.GetComponent<CinemachineBrain>();
            Unity.Assertions.Assert.IsNotNull(_mainCamera);
            Unity.Assertions.Assert.IsNotNull(_mainCameraBrain);

            GameObject isometricTarget = await cameraData.IsometricCameraTarget.InstantiateAsync();
            isometricTarget.transform.position = levelData.SpawnPosition;
            _cameraTarget = isometricTarget.GetComponent<IsometricCameraTarget>();

            GameObject isometricCam = new GameObject("IsometricCam");

            CinemachineCamera cinemachineCam = isometricCam.AddComponent<CinemachineCamera>();
            cinemachineCam.Target.TrackingTarget = isometricTarget.transform;

            CinemachineFollow follow = cinemachineCam.AddComponent<CinemachineFollow>();
            follow.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.LockToTargetNoRoll;
            follow.FollowOffset = new Vector3(0.0f, 0.0f, -cameraData.DistanceOffset);

            follow.TrackerSettings.RotationDamping = cameraData.RotationDamping;
            follow.TrackerSettings.PositionDamping = cameraData.PositionDamping;

            cinemachineCam.AddComponent<CinemachineRotateWithFollowTarget>();
        }

        public override void Process()
        {
            _cameraTarget.UpdateTargetPosition();
        }

        public UnityEngine.Camera GetMainCamera()
        {
            return _mainCamera;
        }

        public CinemachineBrain GetMainCameraBrain()
        {
            return _mainCameraBrain;
        }
    }
}
