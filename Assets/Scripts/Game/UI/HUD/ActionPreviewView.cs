using PFGame.UI.View;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

namespace PFGame.UI
{
    public class ActionPreviewView : CanvasView
    {
        public TextMeshProUGUI ChanceText;
        public Image[] ActionCostIcons;
        public TextMeshProUGUI InvalidTargetText;

        public void SetValidActionPreview(int chancePercentage, int actionCost)
        {
            ChanceText.gameObject.SetActive(true);
            ChanceText.text = string.Format("{0}%", chancePercentage);

            for(int i = 0; i < ActionCostIcons.Length; ++i)
            {
                Image actionCostIcon = ActionCostIcons[i];
                bool activateCostIcon = i < actionCost;
                actionCostIcon.gameObject.SetActive(activateCostIcon);
            }

            InvalidTargetText.gameObject.SetActive(false);
        }

        public void SetInvalidActionText(string invalidReason)
        {
            ChanceText.gameObject.SetActive(false);
            foreach(Image actionCostIcon in ActionCostIcons)
            {
                actionCostIcon.gameObject.SetActive(false);
            }

            InvalidTargetText.gameObject.SetActive(true);
            InvalidTargetText.text = invalidReason;
        }
    }
}
