
using UnityEngine;
using PFGame.Character;

namespace PFGame.AI
{
    public class DeathTask : BaseTask
    {
        PFGame.Animation.CharacterAnimator _animatorComponent;
        
        public DeathTask(PFCharacter character) : base(character)
        {
            character.TryGetComponent<Animation.CharacterAnimator>(out _animatorComponent);
        }
        
        public override PFTaskType GetTaskType()
        {
            return PFTaskType.MoveToPosition;
        }

        public override void OnEnter()
        {
            base.OnEnter();
            _animatorComponent.TriggerDeath();
            

        }
        
        
        
    }
    

}
