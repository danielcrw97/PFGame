using Cysharp.Threading.Tasks;
using Library;
using PFGame.Data;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    public class ActionBarSlot : MonoBehaviour
    {
        public Image ActionImage;
        public Button ActionButton;

        public event Action<CharacterAction> BarSlotClicked;

        CharacterAction _action = new CharacterAction
        {
            ActionGuid = Guid.Empty
        };

        void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(ActionImage);
            Unity.Assertions.Assert.IsNotNull(ActionButton);

            ActionImage.enabled = false;

            ActionButton.onClick.AddListener(OnSlotClicked);
        }

        public void SetAction(CharacterAction action, bool canUseAction)
        {
            _action = action;

            ActionButton.interactable = canUseAction;
        }

        void OnSlotClicked()
        {
            BarSlotClicked.Invoke(_action);
        }
    }
}
