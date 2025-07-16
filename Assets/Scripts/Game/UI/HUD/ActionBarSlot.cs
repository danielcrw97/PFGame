using Library;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(Button))]
    public class ActionBarSlot : MonoBehaviour
    {
        public Image ActionImage;
        Button _button;

        Guid _actionGuid;

        void Awake()
        {
            _button = gameObject.GetComponent<Button>();

            _button.enabled = false;

            if(ActionImage)
            {
                ActionImage.enabled = false;
            }
        }

        public void SetAction(Guid actionGuid)
        {
            _actionGuid = actionGuid;

            if(actionGuid == Guid.Empty)
            {
                _button.enabled = false;

                if(ActionImage)
                {
                    ActionImage.enabled = false;
                }
            }
        }
    }
}
