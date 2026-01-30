using Data;
using JetBrains.Annotations;
using NUnit.Framework;
using PFGame.Data;
using PFGame.Debug;
using PFGame.PFCamera;
using PFGame.Player;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameSelectionManager : BaseGameManager
{
    public UnityEvent<RaycastHit> SelectedEvent = new UnityEvent<RaycastHit>();

    InputAction _mousePositionAction;
    InputAction _selectAction;

    List<IHoverable> _hoverableList = new List<IHoverable>();
    RaycastHit _selectionRay;

    public override void Init()
    {
        _mousePositionAction = InputSystem.actions.FindAction("MousePos");
        _selectAction = InputSystem.actions.FindAction("Select");
    }

    public override void Process()
    {
        GameCameraManager cameraManager = GameManagerMap.GetManager<GameCameraManager>();
        UnityEngine.Camera mainCamera = cameraManager.GetMainCamera();

        Vector2 mousePosition = _mousePositionAction.ReadValue<Vector2>();
        Ray mouseRay = mainCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0.0f));

        Collider prevObject = _selectionRay.collider;

        // If we are on a UI object don't select anything
        if(EventSystem.current.IsPointerOverGameObject())
        {
            _selectionRay = new RaycastHit();
        }
        else
        {
            GlobalSelectionData selectionData = GlobalSOManager.GetGlobalSO<GlobalSelectionData>();

            const float selectionMaxDist = 1000.0f;
            Physics.Raycast(mouseRay, out _selectionRay, selectionMaxDist, selectionData.SelectionLayerMask);
        }

        if(prevObject != _selectionRay.collider)
        {
            if(_selectionRay.collider != null)
            {
                _selectionRay.collider.gameObject.GetComponents<IHoverable>(_hoverableList);
                foreach(IHoverable hoverable in _hoverableList)
                {
                    hoverable.OnHoverStart();
                }
                _hoverableList.Clear();
            }

            if(prevObject != null)
            {
                prevObject.GetComponents<IHoverable>(_hoverableList);
                foreach (IHoverable hoverable in _hoverableList)
                {
                    hoverable.OnHoverEnd();
                }
                _hoverableList.Clear();
            }
        }

        if(_selectAction.WasPressedThisFrame() && _selectionRay.collider)
        {
            SelectedEvent.Invoke(_selectionRay);
        }
    }

    public Vector3 GetMousePositionOnPlane(Plane plane)
    {
        GameCameraManager cameraManager = GameManagerMap.GetManager<GameCameraManager>();
        UnityEngine.Camera mainCamera = cameraManager.GetMainCamera();

        Vector2 mousePosition = _mousePositionAction.ReadValue<Vector2>();
        Ray mouseRay = mainCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0.0f));

        if(plane.Raycast(mouseRay, out float enterPosition))
        {
            return mouseRay.GetPoint(enterPosition);
        }

        GameLogger.LogWarning("GameSelectionManager::GetMousePositionOnPlane - Somehow got a screen ray parallel to a plane?");
        return Vector3.zero;
    }

    public RaycastHit GetSelectionHit()
    {
        return _selectionRay;
    }
}
