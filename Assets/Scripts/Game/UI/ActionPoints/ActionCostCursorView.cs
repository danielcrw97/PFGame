using PFGame.UI.View;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI
{
    public class ActionCostCursorView : CanvasView
    {
        public Vector2 CursorOffset;
        public List<Image> ActionImages;

        public void UpdateActionCost(int actionCost)
        {
            if(actionCost == 0)
            {
                DisableView();
            }
            else
            {
                EnableView();

                for(int i = 0; i < ActionImages.Count; ++i)
                {
                    Image actionImage = ActionImages[i];
                    actionImage.enabled = (i < actionCost);
                }

                _rectTransform.sizeDelta = new UnityEngine.Vector2(_rectTransform.sizeDelta.y * actionCost, _rectTransform.sizeDelta.y);
            }
        }
    }
}
