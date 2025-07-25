using UnityEngine;

namespace PFGame.UI.View
{
    public class MainHUDView : CanvasView
    {
        public ActionBarView ActionBarView;

        protected override void Awake()
        {
            base.Awake();

            Unity.Assertions.Assert.IsNotNull(ActionBarView);
            DontDestroyOnLoad(gameObject);
        }

    }
}
