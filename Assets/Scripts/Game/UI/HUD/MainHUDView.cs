using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    public class MainHUDView : CanvasView
    {
        [Header("Actions")]
        public ActionBarView ActionBarView;
        public ActionPointsView ActionPointsView;
        public ActionCostCursorView ActionCostCursorView;

        [Space()]
        public HealthBarGroupView HealthBarGroupView;
        public EndTurnButtonView EndTurnButton;

        public TargetInfoView TargetInfoView;

        protected override void Awake()
        {
            base.Awake();

            Unity.Assertions.Assert.IsNotNull(ActionBarView);
            DontDestroyOnLoad(gameObject);
        }

        public void DisableEncounterElements()
        {
            ActionBarView.DisableView();
            EndTurnButton.DisableView();
            ActionPointsView.DisableView();
        }

        public void EnableEncounterElements()
        {
            ActionBarView.EnableView();
            EndTurnButton.EnableView();
            ActionPointsView.EnableView();
        }
    }
}
