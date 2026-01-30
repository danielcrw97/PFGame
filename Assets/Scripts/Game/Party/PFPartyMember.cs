using PFGame.Character;
using PFGame.Player;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Party
{
    public class PFPartyMember : MonoBehaviour, ICharacterComponent, IInteractable
    {
        PFCharacter _character;

        sbyte _partyIndex;
        bool _isControlled;

        public event Action OnSetControlled;
        public event Action OnClearControlled;

        void Awake()
        {
            _character = GetComponent<PFCharacter>();
            Unity.Assertions.Assert.IsNotNull(_character);
        }

        public void AddToParty(sbyte partyIndex)
        {
            _partyIndex = partyIndex;
            _isControlled = true;
        }

        public void RemoveFromParty()
        {
            _partyIndex = -1;
        }

        public bool IsControlled()
        {
            return _isControlled;
        }

        public void SetControlled(bool controlled)
        {
            if(controlled != _isControlled)
            {
                if(controlled)
                {
                    OnSetControlled.Invoke();
                }
                else
                {
                    OnClearControlled.Invoke();
                }
            }

            _isControlled = controlled;
        }

        public void Process()
        {
        }

        public void ProcessInteractable()
        {

        }

        public void OnSelected()
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.ControlCharacter(_character);
        }

        void OnDestroy()
        {
            OnSetControlled = null;
            OnClearControlled = null;
        }
    }
}
