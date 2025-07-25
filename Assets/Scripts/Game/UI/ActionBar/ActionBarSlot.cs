using Library;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    public class ActionBarSlot : MonoBehaviour
    {
        public Image ActionImage;
        public Button ActionButton;

        Guid _actionGuid = Guid.Empty;

        void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(ActionImage);
            Unity.Assertions.Assert.IsNotNull(ActionButton);

            ActionButton.enabled = false;
            ActionImage.enabled = false;
        }

        public void SetAction(Guid actionGuid)
        {
            _actionGuid = actionGuid;

            if(actionGuid == Guid.Empty)
            {
                ActionButton.enabled = false;
            }
            else
            {
                ActionButton.enabled = true;
            }
        }

        public Guid GetAction()
        {
            return _actionGuid;
        }
    }
}
