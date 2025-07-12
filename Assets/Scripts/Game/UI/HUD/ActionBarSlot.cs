using Library;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(Button))]
    public class ActionBarSlot : MonoBehaviour
    {
        Button _button;
        Image _image;

        SGuid _actionGuid;

        void Awake()
        {
            _button = gameObject.AddComponent<Button>();
            _image = gameObject.AddComponent<Image>();

            _button.enabled = false;
            _image.enabled = false;
        }

        public void SetAction(SGuid actionGuid)
        {
            _actionGuid = actionGuid;

            if(actionGuid == SGuid.NullGuid)
            {
                _button.enabled = false;
                _image.enabled = false;
            }
        }
    }
}
