using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFCamera
{
    [RequireComponent(typeof(CinemachineCamera), typeof(CinemachineFollow))]
    public class IsometricCamera : MonoBehaviour
    {
        CinemachineCamera _camera;

        void Awake()
        {
            _camera = GetComponent<CinemachineCamera>();
        }

        void LateUpdate()
        {
        }
    }
}
