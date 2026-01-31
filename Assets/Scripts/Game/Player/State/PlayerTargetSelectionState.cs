using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.Player
{
    public struct TargetSelectionDisplayParams
    {
        public PFCharacter CurrentTarget;
        public bool IsValidTarget;
        public int SuccessPercentage;
        public byte TotalActionCost;
        public string InvalidTargetReason;
    }

    public abstract class PlayerTargetSelectionState : PlayerState
    {
        protected PFCharacter _source;
        protected CharacterAction _action;
        protected SelectionFlags _selectFlags;
        protected PFTarget _currentTarget;

        InputAction _selectAction;
        InputAction _backAction;

        SelectionType _selectionType;

        protected bool _hasInvalidTarget = false;
        protected List<TargetSelectionDisplayParams> _displayTargets = new List<TargetSelectionDisplayParams>();

        protected PFTaskComponent _taskComp;

        protected PlayerTargetSelectionState(PFCharacter source, CharacterAction characterAction)
        {
            _source = source;
            _action = characterAction;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if (!_source)
            {
                ReturnToDefaultState();
                return;
            }

            if (!_source.TryGetComponent<PFTaskComponent>(out _taskComp))
            {
                ReturnToDefaultState();
                return;
            }

            ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(_action.ActionGuid, out bool found);
            if (!found)
            {
                GameLogger.LogError(string.Format("PlayerTargetSelectionState::OnEnter - No action data for action with guid {0}", _action.ActionGuid.ToString()));
                ReturnToDefaultState();
                return;
            }

            _selectionType = actionData.SelectionType;
            _selectFlags = actionData.SelectionFlags;

            _selectAction = InputSystem.actions.FindAction("Select");
            _backAction = InputSystem.actions.FindAction("Back");

            Unity.Assertions.Assert.IsTrue(_selectAction != null, "PlayerTargetSelectionState::OnEnter - Null select action");
            Unity.Assertions.Assert.IsTrue(_backAction != null, "PlayerTargetSelectionState::OnEnter - Null back action");
        }

        public override void Process()
        {
            base.Process();

            if(_backAction.WasPressedThisFrame())
            {
                ReturnToDefaultState();
                return;
            }

            _displayTargets.Clear();

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            ref readonly ActionData actionData = ref GetActionData();

            bool validTargetForSelection = false;
            InvalidActionOutput invalidOutput = new InvalidActionOutput();
            _currentTarget = default;

            ActionHelperFlags flags = CalculateActionHelperFlags();
            if (selectionHit.collider && selectionHit.collider.TryGetComponent<PFCharacter>(out PFCharacter targetCharacter))
            {
                _currentTarget = new PFTarget(targetCharacter);

                validTargetForSelection = CanSelectAnywhere() || ActionHelpers.IsCharacterValidActionTarget(_source, targetCharacter, _action, in actionData, flags, out invalidOutput);

                int successPercentage = 0;
                if (validTargetForSelection)
                {
                    successPercentage = Mathf.RoundToInt(ActionHelpers.EstimateActionSuccessChance(in actionData, _source, targetCharacter) * 100.0f);
                }

                TargetSelectionDisplayParams displayParams = new TargetSelectionDisplayParams
                {
                    CurrentTarget = targetCharacter,
                    IsValidTarget = validTargetForSelection,
                    SuccessPercentage = successPercentage,
                    InvalidTargetReason = ActionHelpers.GetInvalidTargetReasonString(invalidOutput.Reason, invalidOutput.Inverse),
                    TotalActionCost = actionData.ActionCost
                };

                _displayTargets.Add(displayParams);
            }
            else if(selectionHit.collider && CanSelectNonCharacterTarget())
            {
                _currentTarget = new PFTarget(selectionHit.point);

                validTargetForSelection = ActionHelpers.IsTargetValidActionTarget(_source, _currentTarget, _action, in actionData, flags, out invalidOutput);
            }

            if(CanSelectAnywhere())
            {
                validTargetForSelection = true;
            }

            _hasInvalidTarget = _currentTarget.IsValid && !validTargetForSelection;

            if (validTargetForSelection && _selectAction.WasPressedThisFrame())
            {
                OnSelectValidTarget(_currentTarget);
            }
        }

        public override PlayerUIModel GetUIModel()
        {
            ref readonly ActionData actionData = ref GetActionData();

            return new PlayerUIModel
            {
                HideCharacterHUD = true,
                DisplayTargets = _displayTargets,
                HasInvalidTarget = _hasInvalidTarget,
                IsAttack = actionData.Traits.HasFlag(ActionTraits.Strike)
            };
        }

        protected ref readonly ActionData GetActionData()
        {
            return ref GuidManagerMap.ActionManager.GetGuidObject(_action.ActionGuid);
        }

        protected abstract void OnSelectValidTarget(PFTarget target);

        bool CanSelectNonCharacterTarget() {  return _selectionType == SelectionType.Line || _selectionType == SelectionType.Cone || _selectionType == SelectionType.Burst || _selectionType == SelectionType.Emanation; }

        bool CanSelectAnywhere() { return _selectionType == SelectionType.Line || _selectionType == SelectionType.Cone || _selectionType == SelectionType.Emanation; }

        ActionHelperFlags CalculateActionHelperFlags()
        {
            ActionHelperFlags flags = ActionHelperFlags.None;

            return flags;
        }
    }
}
