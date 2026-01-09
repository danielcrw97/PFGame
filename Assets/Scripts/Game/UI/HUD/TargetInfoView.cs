using PFGame.Player;
using PFGame.UI.View;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI
{
    public class TargetInfoView : CanvasView
    {
        public TextMeshProUGUI TargetName;
        public Slider TargetHealthSlider;
        public ActionPreviewView ActionPreviewView;
        public float VerticalOffset = 50.0f;
        
        public void UpdateWithParams(TargetSelectionDisplayParams displayParams, Vector2 normalizedScreenPos)
        {
            _rectTransform.anchoredPosition = new Vector2(normalizedScreenPos.x * 1920.0f, normalizedScreenPos.y * 1080.0f + VerticalOffset);

            TargetName.text = displayParams.CurrentTarget.GetCharacterName();

            TargetHealthSlider.value = displayParams.CurrentTarget.HealthComponent.GetNormalizedHealth();

            if(displayParams.IsValidTarget)
            {
                ActionPreviewView.SetValidActionPreview(displayParams.SuccessPercentage, displayParams.TotalActionCost);
            }
            else
            {
                ActionPreviewView.SetInvalidActionText(displayParams.InvalidTargetReason);
            }
        }
    }
}
