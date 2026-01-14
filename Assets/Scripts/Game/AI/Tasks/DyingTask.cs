
using System;
using UnityEngine;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Health;
using PFGame.Status;

namespace PFGame.AI
{
    public struct DyingTaskParams
    {
        public PFEffectDealDamage.DamageContext KillingHitDamageContext;
    }
    public class DyingTask : BaseTask
    {
        PFGame.Animation.CharacterAnimator _animatorComponent;
        DyingTaskParams _taskParams;
        
        public DyingTask(DyingTaskParams dyingTaskParams, PFCharacter character) : base(character)
        {
            character.TryGetComponent<Animation.CharacterAnimator>(out _animatorComponent);
            _taskParams = dyingTaskParams;
        }
        
        public override PFTaskType GetTaskType()
        {
            return PFTaskType.Dying;
        }

        public override void OnEnter()
        {
            base.OnEnter();
            // we should trigger a seperate animation here
            _animatorComponent.TriggerDeath();
            
            // Move initiative position to directly before the currently ongoing turn
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            int currentTurnIndex = encounterManager.GetActiveParticipantIndex();
            encounterManager.SetParticipantRoundIndex(currentTurnIndex, _character);
            // Apply the dying status
            if (_character.TryGetComponent<PFStatusComponent>(out PFStatusComponent statusComponent))
            {
                // determine at which rank the status will be applied
                int baseRank = (_taskParams.KillingHitDamageContext.DamageFlags & DamageFlags.DealDouble) != 0 ? 2 : 1;
                int woundedRank = statusComponent.GetRankForStatus(PFConstants.s_WoundedStatusGuid);
                int finalRank = Math.Max(4, baseRank + woundedRank);
                
                statusComponent.AddStatus(PFConstants.s_DyingStatusGuid, _character, new PFDuration(), (byte)finalRank);
            }
        }

        public override void Process()
        {
            
        }
    }
    

}
