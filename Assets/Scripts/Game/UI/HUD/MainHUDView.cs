using UnityEngine;

namespace PFGame.UI.View
{
    public class MainHUDView : CanvasView
    {
        public ActionBarView ActionBarView;

        void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(ActionBarView);
            DontDestroyOnLoad(gameObject);
        }

    }
}
