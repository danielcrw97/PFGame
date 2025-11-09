using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Party;
using PFGame.Player;
using PFGame.UI.View;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.UI.Controller
{
    public class MainHUDController
    {
        MainHUDView _hudView;
        ActionBarController _barController;
        HealthBarController _healthBarController;

        List<PFHero> _cachedSelectionList = new List<PFHero>();

        PFHero _hudCharacter;

        bool _hidingHUD = false;

        public MainHUDController(MainHUDView hudView)
        {
            _hudView = hudView;
            _barController = new ActionBarController(_hudView.ActionBarView);
            _healthBarController = new HealthBarController(_hudView.HealthBarGroupView);
        }

        public void Init()
        {
            ClearCharacterHUD();

            _barController.Init();

            _hudView.EndTurnButton.Button.onClick.AddListener(OnPressEndTurn);

            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.OnPartyControlChanged += OnPartySelectionChanged;

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.EncounterStoppedEvent += OnEncounterStopped;
        }

        public void Process()
        {
            bool shouldHideHUD = ShouldHideHUD();
            if(shouldHideHUD && !_hidingHUD)
            {
                _hudView.DisableInteractableElements();
                _hidingHUD = true;
            }
            else if(!shouldHideHUD && _hidingHUD)
            {
                _hudView.EnableInteractableElements();
                _hidingHUD = false;
            }

            _barController.Process();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.IsEncounterActive())
            {
                _healthBarController.UpdateHealthBars();
            }
        }

        public void Cleanup()
        {
            GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
            partyManager.OnPartyControlChanged -= OnPartySelectionChanged;

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.EncounterStoppedEvent -= OnEncounterStopped;

            _barController.Cleanup();
            _healthBarController.ClearHealthBars();

            _cachedSelectionList.Clear();
            _hudCharacter = null;
        }

        void OnEncounterStopped()
        {
            _healthBarController.ClearHealthBars();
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
                    RegisterCharacterEvents(selectedCharacter);
                }

                if(_hudCharacter)
                {
                    UnregisterCharacterEvents(_hudCharacter);
                }

                _hudCharacter = selectedCharacter;
            }
        }

        void UpdateSelectedCharacterHUD()
        {
            PFHero selectedCharacter = _cachedSelectionList.Count == 1 ? _cachedSelectionList[0] : null;
            if (selectedCharacter)
            {
                UpdateHUDForCharacter(selectedCharacter);
            }
        }

        void UpdateHUDForCharacter(PFHero selectedCharacter)
        {
            _barController.UpdateForCharacter(selectedCharacter);
        }

        void RegisterCharacterEvents(PFHero selectedCharacter)
        {
            if(selectedCharacter.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.FinishedActionEvent += UpdateSelectedCharacterHUD;
                combatComp.TurnStartEvent += UpdateSelectedCharacterHUD;
            }

            if(selectedCharacter.TryGetComponent<NavigationComponent>(out NavigationComponent navComp))
            {
                navComp.FinishedGridMovementEvent += UpdateSelectedCharacterHUD;
            }

        }

        void UnregisterCharacterEvents(PFHero selectedCharacter)
        {
            if (selectedCharacter.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComp))
            {
                combatComp.FinishedActionEvent -= UpdateSelectedCharacterHUD;
                combatComp.TurnStartEvent -= UpdateSelectedCharacterHUD;
            }

            if (selectedCharacter.TryGetComponent<NavigationComponent>(out NavigationComponent navComp))
            {
                navComp.FinishedGridMovementEvent -= UpdateSelectedCharacterHUD;
            }
        }

        void OnPressEndTurn()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if (!encounterManager.IsPlayersTurn())
                return;

            encounterManager.EndCurrentTurn();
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
