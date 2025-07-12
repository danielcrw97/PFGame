using Library.FSM;
using PFGame.Character;
using UnityEngine;

namespace PFGame.AI
{
    public abstract class BaseTask : FSMState
    {
        PFCharacter _character;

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
