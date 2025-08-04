using PFGame.Character;
using UnityEngine;

namespace PFGame.AI
{
    public class IdleTask : BaseTask
    {
        public IdleTask(PFCharacter character) : base(character)
        {
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.Idle;
        }
    }
}
