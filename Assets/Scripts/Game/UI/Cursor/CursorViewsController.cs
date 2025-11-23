using PFGame.PFCamera;
using PFGame.Player;
using PFGame.UI.Controller;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.UI
{
    public class CursorViewsController
    {
        ActionCostCursorView _actionCostView;

        InputAction _mousePosInput;

        public CursorViewsController(ActionCostCursorView actionCostView)
        {
            _actionCostView = actionCostView;
            _mousePosInput = InputSystem.actions.FindAction("MousePos");
        }

        public void Process()
        {
            Vector2 mousePos = _mousePosInput.ReadValue<Vector2>();

            GameCameraManager cameraManager = GameManagerMap.GetManager<GameCameraManager>();
            UnityEngine.Camera mainCamera = cameraManager.GetMainCamera();
            if (!mainCamera)
                return;

            Vector2 normalizedMousePos = mainCamera.ScreenToViewportPoint(mousePos);

            if(_actionCostView.gameObject.TryGetComponent<RectTransform>(out RectTransform rectTransform))
            {
                rectTransform.anchoredPosition = new Vector2(MainHUDController.scalingViewportXSize * normalizedMousePos.x, MainHUDController.scalingViewportYSize * normalizedMousePos.y);
                rectTransform.anchoredPosition = rectTransform.anchoredPosition + _actionCostView.CursorOffset;
            }

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            PlayerState playerState = playerManager.GetCurrentPlayerState();
            if(playerState != null)
            {
                _actionCostView.UpdateActionCost(playerState.GetDisplayedActionCost());
            }
        }

        public void LateProcess()
        {

        }
    }
}
