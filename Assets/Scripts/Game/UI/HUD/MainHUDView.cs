using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    public class MainHUDView : CanvasView
    {
        public ActionBarView ActionBarView;
        public HealthBarGroupView HealthBarGroupView;
        public EndTurnButtonView EndTurnButton;

        protected override void Awake()
        {
            base.Awake();

            Unity.Assertions.Assert.IsNotNull(ActionBarView);
            DontDestroyOnLoad(gameObject);
        }

        public void DisableInteractableElements()
        {
            ActionBarView.DisableView();
            EndTurnButton.DisableView();
        }

        public void EnableInteractableElements()
        {
            ActionBarView.EnableView();
            EndTurnButton.EnableView();
        }
    }
}
