using NUnit.Framework;
using PFGame.Character;
using PFGame.Party;
using PFGame.Player;
using PFGame.UI.View;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.UI.Cotnroller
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
            _currentHero = hero;
            _barView.EnableView();
            _barView.UpdateActionBarWithActions(hero.GetActionBarList());
        }

        public void HideBar()
        {
            _barView.DisableView();
        }

        void SlotClicked(Guid actionGuid)
        {
            if (!_currentHero)
                return;

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            SelectTargetParams selectTargetParams = new SelectTargetParams();
            selectTargetParams.ActionGuid = actionGuid;
            selectTargetParams.SourceCharacter = _currentHero;

            PlayerSelectTargetState selectTargetState = new PlayerSelectTargetState(selectTargetParams);
            playerManager.SetPlayerState(selectTargetState);
        }
    }
}
