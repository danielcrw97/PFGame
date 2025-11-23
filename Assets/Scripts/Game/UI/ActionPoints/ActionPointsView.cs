using PFGame.UI.View;
using System.Collections.Generic;
using UnityEngine.UI;

namespace PFGame.UI
{
    public class ActionPointsView : CanvasView
    {
        public List<Image> ActionIcons;

        public void UpdateFromActionsRemaining(int numActionsRemaining)
        {
            for(int i = 0; i < ActionIcons.Count; ++i)
            {
                Image actionImage = ActionIcons[i];
                actionImage.enabled = i < numActionsRemaining;
            }
        }
    }
}
