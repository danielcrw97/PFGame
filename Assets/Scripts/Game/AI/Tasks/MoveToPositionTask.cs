using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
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
                GameLogger.LogError("MoveToPositionTask::OnEnter - Null nav component for character");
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
        }

        public override void Process()
        {
            base.Process();

            PFCharacter character = GetCharacter();
            if (_navComponent.HasReachedDestination())
            {
                QuitState();
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if (encounterManager.IsEncounterActive() && encounterManager.IsInEncounter(GetCharacter()))
            {
                _navComponent.OnFinishGridMovement();
            }
            else
            {
                if (_navComponent && _navComponent.GetFollowerEntity().entityExists)
                {
                    _navComponent.GetFollowerEntity().destination = GetCharacter().transform.position;
                }
            }

            PFCharacter character = GetCharacter();
            if (character.TryGetComponent<HighlightController>(out HighlightController highlightController))
            {
                highlightController.ClearDestinationHighlight();
            }
        }
    }
}
