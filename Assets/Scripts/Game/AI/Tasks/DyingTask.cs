
using System;
using Pathfinding.PID;
using UnityEngine;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Dice;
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
            _animatorComponent.TriggerDying();
            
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
                int finalRank = Math.Min(4, baseRank + woundedRank);
                
                statusComponent.AddStatus(PFConstants.s_DyingStatusGuid, _character, new PFDuration(), (byte)finalRank);
            }

            if (_character.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComponent))
            {
                
                combatComponent.SetCanAct(false);
                combatComponent.TurnStartEvent += OnTurnStart;
            }
            
            if (_character.TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
            {
                healthComponent.E_DamageDealt += OnDamageDealt;
            }
        }

        public void OnTurnStart()
        {
            int DC = 10;
            if (_character.TryGetComponent<PFStatusComponent>(out PFStatusComponent statusComponent))
            {
                int dyingRank = statusComponent.GetRankForStatus(PFConstants.s_DyingStatusGuid);
                if (dyingRank == 0)
                {
                    UnityEngine.Debug.LogError(
                        "DyingTask::Process - Dying task is active but the dying status is not present!");
                }

                DC += (dyingRank - 1);


                FlatCheckMaker checkMaker = new FlatCheckMaker(DC);
                checkMaker.MakeCheck();

                switch (checkMaker.Result)
                {
                    case CheckResult.CriticalFailure:
                        statusComponent.ModifyStatusRank(PFConstants.s_DyingStatusGuid, 2);
                        break;
                    case CheckResult.Failure:
                        statusComponent.ModifyStatusRank(PFConstants.s_DyingStatusGuid, 1);
                        break;
                    case CheckResult.Success:
                        statusComponent.ModifyStatusRank(PFConstants.s_DyingStatusGuid, -1);
                        break;
                    case CheckResult.CriticalSuccess:
                        statusComponent.ModifyStatusRank(PFConstants.s_DyingStatusGuid, -2);
                        break;
                }
                CheckRemoveOrDeath();
               
            }
        }

        private void OnDamageDealt(PFEffectDealDamage.DamageContext damageContext)
        {
           
            int rankIncrease = damageContext.DamageFlags == DamageFlags.DealDouble ? 2 : 1;
            if (_character.TryGetComponent<PFStatusComponent>(out PFStatusComponent statusComponent))
            {
                statusComponent.ModifyStatusRank(PFConstants.s_DyingStatusGuid, rankIncrease);
            }
            CheckRemoveOrDeath();
        }
        
        private void CheckRemoveOrDeath()
        {
            if (!_character.TryGetComponent<PFStatusComponent>(out PFStatusComponent statusComponent))
            {
                UnityEngine.Debug.LogError("DyingTask::CheckRemoveOrDeath - Character has no status component!");
                return;
            }
            int updatedDyingRank = statusComponent.GetRankForStatus(PFConstants.s_DyingStatusGuid);
           
            if (updatedDyingRank == 0)
            {
                _animatorComponent.TriggerRecoveredFromDying();
                var healthComp = _character.GetComponent<HealthComponent>();
                healthComp.Heal(1);
                QuitState();
            }
            if (updatedDyingRank >= 4)
            {
                UnityEngine.Debug.Log("Character has died from dying status.");
                    
            }
            
            UnityEngine.Debug.Log("The updated dying rank is: " + updatedDyingRank);
        }
        
        public override void Process()
        {
            base.Process();
            UnityEngine.Debug.Log("Processed the dying task");
        }
        
        public override void OnExit()
        {
            UnityEngine.Debug.Log("Exited the dying task");
            
            if (_character.TryGetComponent<PFCombatComponent>(out PFCombatComponent combatComponent))
            {
                combatComponent.SetCanAct(true);
                combatComponent.TurnStartEvent -= OnTurnStart;
            }
            
            if (_character.TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
            {
                healthComponent.E_DamageDealt -= OnDamageDealt;
            }
        }
    }
    

    

}
