using Pathfinding;
using PFGame.Character;
using PFGame.VFX;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace PFGame.AI
{
    public class MoveToPositionTask : BaseTask
    {
        Vector3 _destination;
        FollowerEntity _navComponent;

        HighlightController _highlightController;

        public MoveToPositionTask(PFCharacter character, Vector3 position) : base(character)
        {
            _destination = position;
            character.TryGetComponent<FollowerEntity>(out _navComponent);
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.MoveToPosition;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            PFCharacter character = GetCharacter();
            if (_navComponent)
            {
                _navComponent.SetDestination(_destination);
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
            if (_navComponent.reachedEndOfPath)
            {
                QuitState();
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            if(_navComponent && _navComponent.entityExists)
            {
                _navComponent.destination = GetCharacter().transform.position;
            }

            PFCharacter character = GetCharacter();
            if (_highlightController)
            {
                _highlightController.ClearDestinationHighlight();
            }
        }
    }
}
