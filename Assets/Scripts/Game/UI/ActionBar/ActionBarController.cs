using Assets.Scripts.Game.Player.State;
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

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(action.ActionGuid, out bool success);
            if (!success)
                return;

            switch(actionData.SelectionType)
            {
                case SelectionType.SingleTarget:
                    StartSingleTargetSelect(action);
                    break;

                case SelectionType.MultiTarget:
                    StartMultiTargetSelect(action, in actionData);
                    break;

                case SelectionType.Cone:
                case SelectionType.Line:
                    StartDirectionalTargetSelect(action, in actionData);
                    break;

                default:
                    break;
            }
        }

        void StartSingleTargetSelect(CharacterAction action)
        {
            SelectTargetParams selectTargetParams = new SelectTargetParams();
            selectTargetParams.CharacterAction = action;
            selectTargetParams.SourceCharacter = _currentHero;

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            PlayerSelectSingleTargetState selectTargetState = new PlayerSelectSingleTargetState(selectTargetParams);
            playerManager.SetPlayerState(selectTargetState);
        }

        void StartMultiTargetSelect(CharacterAction action, in ActionData actionData)
        {
            SelectMultiTargetParams selectTargetParams = new SelectMultiTargetParams
            {
                SourceCharacter = _currentHero,
                CharacterAction = action,
                MaxNumTargets = Mathf.Max(actionData.NumTargets, 1)
            };

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            PlayerSelectMultiTargetState multiSelectState = new PlayerSelectMultiTargetState(selectTargetParams);
            playerManager.SetPlayerState(multiSelectState);
        }

        void StartDirectionalTargetSelect(CharacterAction action, in ActionData actionData)
        {
            SelectDirectionParams selectDirectionParams = new SelectDirectionParams
            {
                Source = _currentHero,
                CharacterAction = action,
                SelectionType = actionData.SelectionType
            };

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();

            PlayerSelectDirectionState selectDirectionState = new PlayerSelectDirectionState(selectDirectionParams);
            playerManager.SetPlayerState(selectDirectionState);
        }
    }
}
