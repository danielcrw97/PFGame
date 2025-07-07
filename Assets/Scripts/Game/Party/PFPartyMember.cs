using PFGame.Player;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Party
{
    public class PFPartyMember : MonoBehaviour, ICharacterComponent, ISelectable
    {
        sbyte _partyIndex;
        bool _isControlled;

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
            _isControlled = controlled;
        }

        public void Process()
        {
        }

        public void OnSelected()
        {
            // Clear other party members being controlled and select this one
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.ClearSelections();
            _isControlled = true;
        }
    }
}
