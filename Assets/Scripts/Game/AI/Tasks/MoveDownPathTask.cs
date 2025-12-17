using PFGame.Character;
using PFGame.Combat;
using PFGame.Debug;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace PFGame.AI
{
    public class MoveDownPathTask : BaseTask
    {
        Pathfinding.Path _path;
        NavigationComponent _navComponent;

        public MoveDownPathTask(PFCharacter character, Pathfinding.Path pathToFollow)
            : base(character)
        {
            _path = pathToFollow;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.MoveDownPath;
        }

        public override void OnEnter()
        {
            _navComponent = GetCharacter().GetComponent<NavigationComponent>();
            if (!_navComponent)
            {
                GameLogger.LogError(string.Format("MoveDownPathTask::OnEnter - No nav component for {0}", GetCharacter().GetData().Name));
                QuitState();
                return;
            }

            _navComponent.SetNavPath(_path);
        }

        public override void OnExit()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.IsEncounterActive() && encounterManager.IsInEncounter(GetCharacter()))
            {
                _navComponent.OnFinishGridMovement();
            }
        }

        public override void Process()
        {
            if (_navComponent.HasReachedDestination())
            {
                QuitState();
            }
        }
    }
}