using NUnit.Framework;
using PFGame.Character;
using PFGame.Party;
using PFGame.Player;
using PFGame.UI.Cotnroller;
using PFGame.UI.View;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.UI.Controller
{
    public class MainHUDController
    {
        MainHUDView _hudView;
        ActionBarController _barController;

        List<PFHero> _cachedSelectionList = new List<PFHero>();
        PFHero _hudCharacter;

        bool _hidingHUD = false;

        public MainHUDController(MainHUDView hudView)
        {
            _hudView = hudView;
            _barController = new ActionBarController(_hudView.ActionBarView);
        }

        public void Init()
        {
            ClearCharacterHUD();

            _barController.Init();

            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.OnPartyControlChanged += OnPartySelectionChanged;
        }

        public void Process()
        {
            bool shouldHideHUD = ShouldHideHUD();
            if(shouldHideHUD && !_hidingHUD)
            {
                _hudView.DisableView();
                _hidingHUD = true;
            }
            else if(!shouldHideHUD && _hidingHUD)
            {
                _hudView.EnableView();
                _hidingHUD = false;
            }

            _barController.Process();
        }

        public void Cleanup()
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.OnPartyControlChanged -= OnPartySelectionChanged;

            _barController.Cleanup();

            _cachedSelectionList.Clear();
            _hudCharacter = null;
        }

        void OnPartySelectionChanged()
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.GetOrderedControlledPartyMembers(ref _cachedSelectionList);

            PFHero selectedCharacter = _cachedSelectionList.Count == 1 ? _cachedSelectionList[0] : null;
            if(selectedCharacter != _hudCharacter)
            {
                if(selectedCharacter)
                {
                    UpdateHUDForCharacter(selectedCharacter);
                }

                _hudCharacter = selectedCharacter;
            }
        }

        void UpdateHUDForCharacter(PFHero selectedCharacter)
        {
            _barController.UpdateForCharacter(selectedCharacter);
        }

        void ClearCharacterHUD()
        {
            // Cleanup HUD referencing a single character
            _barController.HideBar();
        }

        // TODO Later need to split this up into hiding action bar vs hiding everything (like when selecting targets etc)
        bool ShouldHideHUD()
        {
            // Check we have a valid character for hiding the HUD
            if (!_hudCharacter)
                return true;

            // Check the player state
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            if (playerManager.GetCurrentPlayerState().ShouldHideHUD())
                return true;

            return false;
        }
    }
}
