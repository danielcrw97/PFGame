using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

namespace PFGame.PFCamera
{
    public class IsometricCameraTarget : MonoBehaviour
    {
        public LayerMask CameraTargetSurfaceMask;

        public float CameraSpeed = 10.0f;
        public float RotateSpeed = 90.0f;

        InputAction _moveAction;
        InputAction _rotateAction;

        const float _raycastHeight = 100.0f;
        const float _raycastRange = 150.0f;

        void Awake()
        {
            _moveAction = InputSystem.actions.FindAction("Move");
            _rotateAction = InputSystem.actions.FindAction("Rotate");

            Assert.IsNotNull(_moveAction);
            Assert.IsNotNull(_rotateAction);
        }

        public void UpdateTargetPosition()
        {
            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            Vector3 worldSpaceInput = new Vector3(moveInput.y, 0.0f, -moveInput.x);

            Vector3 flatForwardMovement = moveInput.y * transform.forward;
            flatForwardMovement.y = 0.0f;
            flatForwardMovement.Normalize();

            Vector3 flatRightMovement = moveInput.x * transform.right;
            flatRightMovement.y = 0.0f;
            flatRightMovement.Normalize();

            Vector3 localMovement = flatForwardMovement + flatRightMovement;
            localMovement = localMovement * CameraSpeed * Time.deltaTime;

            transform.position += localMovement;

            Vector3 rayStart = transform.position + new Vector3(0.0f, _raycastHeight, 0.0f);
            Ray ray = new Ray(rayStart, Vector3.down);

            if(Physics.Raycast(ray, out RaycastHit rayHit, _raycastRange, CameraTargetSurfaceMask))
            {
                if(AstarPath.active.data.recastGraph.IsPointOnNavmesh(rayHit.point))
                {
                    transform.position = new Vector3(transform.position.x, rayHit.point.y, transform.position.z);
                }
            }

            float rotateAmount = _rotateAction.ReadValue<float>() * RotateSpeed * Time.deltaTime;
            Vector3 rotateEuler = transform.rotation.eulerAngles;
            rotateEuler.y = rotateEuler.y + rotateAmount;
            transform.rotation = Quaternion.Euler(rotateEuler);
        }
    }
}
