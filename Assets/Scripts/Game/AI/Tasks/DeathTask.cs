
using UnityEngine;
using PFGame.Character;
using PFGame.Combat;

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
            return PFTaskType.Death;
        }

        public override void OnEnter()
        {
            base.OnEnter();
            _animatorComponent.TriggerDeath();
            
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.RemoveParticipant(GetCharacter());
        }
        
        
        
    }
    

}
