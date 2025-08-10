using Pathfinding;
using PFGame.Character;
using PFGame.VFX;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static Pathfinding.BlockManager;

namespace PFGame.AI
{
    public class MoveToPositionTask : BaseTask
    {
        Vector3 _destination;
        NavigationComponent _navComponent;

        HighlightController _highlightController;

        public MoveToPositionTask(PFCharacter character, Vector3 position) : base(character)
        {
            _destination = position;
            character.TryGetComponent<NavigationComponent>(out _navComponent);
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.MoveToPosition;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if(!_navComponent)
            {
                Debug.LogError("MoveToPositionTask::OnEnter - Null nav component for character");
                QuitState();
                return;
            }

            PFCharacter character = GetCharacter();
            if (_navComponent)
            {
                _navComponent.SetNavDestination(_destination);
            }
            else
            {
                QuitState();
            }

            if (character.TryGetComponent<HighlightController>(out _highlightController))
            {
                _highlightController.TriggerDestinationHighlight(_destination);
            }
        }

        public override void Process()
        {
            base.Process();

            if(_highlightController)
            {
                _highlightController.UpdateDestination(_destination);
            }

            PFCharacter character = GetCharacter();
            if (_navComponent.GetFollowerEntity().reachedEndOfPath)
            {
                QuitState();
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            if(_navComponent && _navComponent.GetFollowerEntity().entityExists)
            {
                _navComponent.GetFollowerEntity().destination = GetCharacter().transform.position;
            }

            PFCharacter character = GetCharacter();
            if (_highlightController)
            {
                _highlightController.ClearDestinationHighlight();
            }
        }
    }
}
