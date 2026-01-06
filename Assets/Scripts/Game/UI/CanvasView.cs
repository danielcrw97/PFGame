using UnityEngine;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(Canvas), typeof(RectTransform))]
    public class CanvasView : MonoBehaviour
    {
        protected RectTransform _rectTransform;
        protected Canvas _canvas;

        protected virtual void Awake()
        {
            _canvas = GetComponent<Canvas>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void EnableView()
        {
            if (_canvas.enabled)
                return;

            _canvas.enabled = true;
        }

        public void DisableView()
        {
            if (!_canvas.enabled)
                return;

            _canvas.enabled = false;
        }

        protected RectTransform GetRectTransform()
        {
            return _rectTransform;
        }
    }
}
