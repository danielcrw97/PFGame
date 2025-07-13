using Library;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(Button))]
    public class ActionBarSlot : MonoBehaviour
    {
        public Image ActionImage;
        Button _button;

        SGuid _actionGuid;

        void Awake()
        {
            _button = gameObject.GetComponent<Button>();

            _button.enabled = false;

            if(ActionImage)
            {
                ActionImage.enabled = false;
            }
        }

        public void SetAction(SGuid actionGuid)
        {
            _actionGuid = actionGuid;

            if(actionGuid == SGuid.NullGuid)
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
