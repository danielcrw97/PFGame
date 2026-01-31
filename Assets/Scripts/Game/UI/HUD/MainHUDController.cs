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
        public static float scalingViewportXSize = 1920.0f;
        public static float scalingViewportYSize = 1080.0f;

        MainHUDView _hudView;

        // Controllers
        ActionBarController _barController;
        CursorViewsController _cursorViewsController;
        HealthBarController _healthBarController;
        TargetInfoController _targetInfoController;

        List<PFHero> _cachedSelectionList = new List<PFHero>();

        PFHero _hudCharacter;

        bool _hidingHUD = false;

        public MainHUDController(MainHUDView hudView)
        {
            _hudView = hudView;
            _barController = new ActionBarController(_hudView.ActionBarView);
            _healthBarController = new HealthBarController(_hudView.HealthBarGroupView);
            _cursorViewsController = new CursorViewsController(_hudView.ActionCostCursorView);
            _targetInfoController = new TargetInfoController(_hudView.TargetInfoView);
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
        }

        public void LateProcess()
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            PlayerState playerBaseState = playerManager.GetCurrentPlayerState();

            PlayerUIModel playerModel = playerBaseState != null ? playerBaseState.GetUIModel() : default;

            bool shouldHideHUD = ShouldHideCharacterHUD(in playerModel);
            if (shouldHideHUD && !_hidingHUD)
            {
                _hudView.DisableEncounterElements();
                _hidingHUD = true;
            }
            else if (!shouldHideHUD && _hidingHUD)
            {
                _hudView.EnableEncounterElements();
                _hidingHUD = false;
            }

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if (encounterManager.IsEncounterActive())
            {
                _healthBarController.UpdateHealthBars();
            }

            ProcessActionsRemaining();

            _targetInfoController.LateProcess(in playerModel);
            _cursorViewsController.LateProcess(in playerModel);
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
            PFCombatComponent combatComp = selectedCharacter.CombatComponent;
            combatComp.FinishedActionEvent += UpdateSelectedCharacterHUD;
            combatComp.TurnStartEvent += UpdateSelectedCharacterHUD;

            if (selectedCharacter.TryGetComponent<NavigationComponent>(out NavigationComponent navComp))
            {
                navComp.FinishedGridMovementEvent += UpdateSelectedCharacterHUD;
            }

        }

        void UnregisterCharacterEvents(PFHero selectedCharacter)
        {
            PFCombatComponent combatComp = selectedCharacter.CombatComponent;
            if (combatComp != null)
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

        void ProcessActionsRemaining()
        {
            if(_hudCharacter && _hudCharacter.CombatComponent != null)
            {
                _hudView.ActionPointsView.UpdateFromActionsRemaining(_hudCharacter.CombatComponent.GetRemainingActions());
            }
        }

        // TODO Later need to split this up into hiding action bar vs hiding everything (like when selecting targets etc)
        bool ShouldHideCharacterHUD(in PlayerUIModel playerModel)
        {
            // Check we have a valid character for hiding the HUD
            if (!_hudCharacter)
                return true;

            // Check the player state
            if (playerModel.HideCharacterHUD)
                return true;

            return false;
        }
    }
}
