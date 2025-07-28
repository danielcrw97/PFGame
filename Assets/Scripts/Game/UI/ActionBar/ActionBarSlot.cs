using Cysharp.Threading.Tasks;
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

        public event Action<Guid> BarSlotClicked;

        Guid _actionGuid = Guid.Empty;

        void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(ActionImage);
            Unity.Assertions.Assert.IsNotNull(ActionButton);

            ActionButton.enabled = false;
            ActionImage.enabled = false;

            ActionButton.onClick.AddListener(OnSlotClicked);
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

        void OnSlotClicked()
        {
            BarSlotClicked.Invoke(_actionGuid);
        }
    }
}
