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
            _barView.EnableView();

            _barView.UpdateActionBarWithActions(hero.GetActionBarList());
        }

        public void HideBar()
        {
            _barView.DisableView();
        }

        void SlotClicked(Guid actionGuid)
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            SelectTargetParams selectTargetParams = new SelectTargetParams();
            selectTargetParams.ActionGuid = actionGuid;

            PlayerSelectTargetState selectTargetState = new PlayerSelectTargetState(selectTargetParams);
            playerManager.SetPlayerState(selectTargetState);
        }
    }
}
