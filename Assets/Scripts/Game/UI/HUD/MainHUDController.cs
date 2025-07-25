using NUnit.Framework;
using PFGame.Character;
using PFGame.Party;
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
            partyManager.OnSelectionChanged += OnPartySelectionChanged;
        }

        public void Process()
        {
            _barController.Process();
        }

        public void Cleanup()
        {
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
                else
                {
                    ClearCharacterHUD();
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
    }
}
