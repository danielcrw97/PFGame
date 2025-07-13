using Pathfinding;
using PFGame.Character;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace PFGame.AI
{
    public class MoveToPositionTask : BaseTask
    {
        Vector3 _destination;
        FollowerEntity _navComponent;

        public MoveToPositionTask(PFCharacter character, Vector3 position) : base(character)
        {
            _destination = position;
            character.TryGetComponent<FollowerEntity>(out _navComponent);
        }

        public override void OnEnter()
        {
            base.OnEnter();

            PFCharacter character = GetCharacter();
            if(_navComponent)
            {
                _navComponent.SetDestination(_destination);
            }
            else
            {
                QuitState();
            }
        }

        public override void Process()
        {
            base.Process();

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
        }
    }
}
