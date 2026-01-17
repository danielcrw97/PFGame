using NUnit.Framework;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Party;
using PFGame.Player;
using PFGame.UI.View;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.UI.Controller
{
    public class ActionBarController
    {
        PFHero _currentHero;
        ActionBarView _barView;

        public ActionBarController(ActionBarView barView)
        {
            _barView = barView;
        }

        public void Init()
        {
            GameManagerMap.GetManager<GamePartyManager>();

            List<ActionBarSlot> barSlots = _barView.GetBarSlots();
            foreach (ActionBarSlot slot in barSlots)
            {
                slot.BarSlotClicked += SlotClicked;
            }
        }

        public void Process()
        {

        }

        public void Cleanup()
        {
            List<ActionBarSlot> barSlots = _barView.GetBarSlots();
            foreach (ActionBarSlot slot in barSlots)
            {
                slot.BarSlotClicked -= SlotClicked;
            }
        }

        public void UpdateForCharacter(PFHero hero)
        {
            if (_currentHero) _currentHero.CombatComponent.OnCanActStateChanged -= Refresh;
            _currentHero = hero;
            if (_currentHero) _currentHero.CombatComponent.OnCanActStateChanged += Refresh;

            Refresh();
        }

        public void Refresh()
        {
            PFCombatComponent combatComp = _currentHero.CombatComponent;
            byte actionsRemaining = combatComp ? combatComp.GetRemainingActions() : (byte)0;

            _barView.UpdateActionBarWithActions(_currentHero, _currentHero.GetActionBarList());
        }

        public void HideBar()
        {
            _barView.DisableView();
        }

        void SlotClicked(CharacterAction action)
        {
            if (!_currentHero)
                return;

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            SelectTargetParams selectTargetParams = new SelectTargetParams();
            selectTargetParams.CharacterAction = action;
            selectTargetParams.SourceCharacter = _currentHero;

            PlayerSelectSingleTargetState selectTargetState = new PlayerSelectSingleTargetState(selectTargetParams);
            playerManager.SetPlayerState(selectTargetState);
        }
    }
}
