using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PFGame.Player
{
    public class PlayerEncounterState : PlayerState
    {
        InputAction _selectAction;

        LayerMask _navigatableLayer;

        Pathfinding.Path _currentPath;

        public override void OnEnter()
        {
            base.OnEnter();

            _selectAction = InputSystem.actions.FindAction("Select");

            _navigatableLayer = (1 << LayerMask.NameToLayer("Floor")) | (1 << LayerMask.NameToLayer("Stairs"));
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void Process()
        {
            base.Process();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(!encounterManager.IsEncounterActive())
            {
                SwitchToState(new PlayerDefaultState());
                return;
            }

            if(!encounterManager.IsPlayersTurn())
            {
                return;
            }

            PFCharacter activeCharacter = encounterManager.GetActiveCharacter();

            PFTaskComponent taskComponent = activeCharacter.GetComponent<PFTaskComponent>();
            Unity.Assertions.Assert.IsNotNull(taskComponent, string.Format("PlayerEncounterState::Process - " +
                "{0} is missing task component.", activeCharacter.GetData().Name));

            PFCombatComponent combatComponent = activeCharacter.GetComponent<PFCombatComponent>();
            Unity.Assertions.Assert.IsNotNull(combatComponent, string.Format("PlayerEncounterState::Process - {0} is missing combat component",
                activeCharacter.GetData().Name));

            byte remainingActions = combatComponent.GetRemainingActions();

            // If our active character is not idling we disable movement etc
            // TODO dcrowe - Instead of polling here maybe have a seperate waiting state for this to disable UI etc
            BaseTask currentTask = taskComponent.GetCurrentTask();
            if (currentTask == null || currentTask.GetTaskType() != PFTaskType.Idle)
            {
                return;
            }

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();

            if(selectionHit.collider)
            {
                ProcessActiveCharacterMovement(activeCharacter, taskComponent, selectionHit);
            }
        }

        void ProcessActiveCharacterMovement(PFCharacter activeCharacter, PFTaskComponent taskComponent, RaycastHit selectionHit)
        {
            NavigationComponent navComponent = activeCharacter.GetComponent<NavigationComponent>();
            Unity.Assertions.Assert.IsNotNull(navComponent, string.Format("PlayerEncounterState::Process - " +
                "{0} is missing navigation component.", activeCharacter.GetData().Name));

            // Calculate the path we want to use
            if ((1 << selectionHit.collider.gameObject.layer & _navigatableLayer) != 0)
            {
                if(TryGetDestinationForNavigationHit(selectionHit, out Vector3 hoveredPos))
                {
                    navComponent.CalculatePathToDestination(hoveredPos, OnFoundPath);
                }
            }
            else
            {
                _currentPath = null;
            }

            // TODO dcrowe - draw the path, show if it's possible with current actions etc
            if (_currentPath != null)
            {

            }

            if (_selectAction.WasPressedThisFrame())
            {
                if (_currentPath != null)
                {
                    taskComponent.SetNewTask(new MoveDownPathTask(activeCharacter, _currentPath));
                }
            }
        }

        void OnFoundPath(Pathfinding.Path foundPath)
        {
            _currentPath = foundPath;
        }

        bool TryGetDestinationForNavigationHit(RaycastHit hit, out Vector3 position)
        {
            position = Vector3.zero;

            Pathfinding.NNInfo nearestNode = AstarPath.active.GetNearest(hit.point);
            if(nearestNode.node != null)
            {
                position = (Vector3)nearestNode.node.position;
                return true;
            }

            return false;
        }
    }
}
