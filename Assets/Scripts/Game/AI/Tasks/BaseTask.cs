using Library.FSM;
using PFGame.Character;
using UnityEngine;

namespace PFGame.AI
{
    public enum PFTaskType
    {
        Idle,
        MoveToPosition,
        PerformAction,
        WeaponAttack,
        MoveDownPath,
        NPCTaskTurn,
        PerformMultiAction,
        Ability,
        Death,
        Dying,
    }

    public abstract class BaseTask : FSMTimedState
    {
        protected PFCharacter _character;

        public abstract PFTaskType GetTaskType();

        protected BaseTask(PFCharacter character)
        {
            Unity.Assertions.Assert.IsNotNull(character, "Constructed task with null character");
            _character = character;
        }

        protected PFCharacter GetCharacter()
        {
            return _character;
        }
    }
}
