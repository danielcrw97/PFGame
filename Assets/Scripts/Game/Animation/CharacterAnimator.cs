using NUnit.Framework;
using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

namespace PFGame.Animation
{
    [RequireComponent(typeof(Animator), typeof(NavigationComponent))]
    public class CharacterAnimator : MonoBehaviour, ICharacterComponent
    {
        Animator _animator;
        PFCharacter _character;
        NavigationComponent _navComponent;

        AnimatorOverrideController _overrides;

        public event Action AbilityEffectsAnimEvent;

        public event Action AttackFinishedAnimEvent;
        public event Action AbilityFinishedAnimEvent;

        static readonly int _speedHash = Animator.StringToHash("Speed");
        static readonly int _inCombatHash = Animator.StringToHash("InCombat");
        static readonly int _rhAttackHash = Animator.StringToHash("RHAttack");
        static readonly int _triggerAbilityHash = Animator.StringToHash("TriggerAbility");
        private static readonly int _killedTriggerHash = Animator.StringToHash("IsKilled");
        private static readonly int _recoveredFromDyingTriggerHash = Animator.StringToHash("IsRecovered");
        private static readonly int _isDyingTriggerHash = Animator.StringToHash("IsDying");

        int _lowerBodyMovementLayerIndex;

        void Awake()
        {
            _animator = GetComponent<Animator>();
            _character = GetComponent<PFCharacter>();
            _navComponent = GetComponent<NavigationComponent>();

            if(_animator.runtimeAnimatorController is not AnimatorOverrideController)
            {
                _overrides = new AnimatorOverrideController(_animator.runtimeAnimatorController);
                _animator.runtimeAnimatorController = _overrides;
            }

            _lowerBodyMovementLayerIndex = _animator.GetLayerIndex("Movement_Override");
        }

        public void SetAnimatorOverrides(AnimatorOverrideController overrides)
        {
            // Not sure if we need to cleanup the existing controller first or if Unity handles that for us?
            //RuntimeAnimatorController existingController = _animator.runtimeAnimatorController;

            _overrides = overrides;
            _animator.runtimeAnimatorController = overrides;

            //Destroy(existingController);
        }

        public void Process()
        {
            float currentSpeed = _navComponent.GetCurrentSpeed();
            _animator.SetFloat(_speedHash, currentSpeed);

            const float movementLayerWeightThreshold = 0.2f;
            float movementWeight = Mathf.Clamp(currentSpeed / movementLayerWeightThreshold, 0.0f, 1.0f);
            _animator.SetLayerWeight(_lowerBodyMovementLayerIndex, movementWeight);
        }

        public void SetInCombat(bool inCombat)
        {
            _animator.SetBool(_inCombatHash, inCombat);
        }

        public void TriggerWeaponAttack(bool isRightHand)
        {
            _animator.SetTrigger(_rhAttackHash);
        }

        public void TriggerAbility()
        {
            _animator.SetTrigger(_triggerAbilityHash);
        }

        public void SetAbilityOverride(AnimationClip abilityClip)
        {
            _overrides["UseAbility"] = abilityClip;
        }

        public void TriggerDeath()
        {
            _animator.SetTrigger(_killedTriggerHash);
        }
        
        public void TriggerDying()
        {
            _animator.SetTrigger(_isDyingTriggerHash);
        }

        public void TriggerRecoveredFromDying()
        {
            _animator.SetTrigger(_recoveredFromDyingTriggerHash);
        }
        

        public void ApplyEffects()
        {
            if(AbilityEffectsAnimEvent != null)
            {
                AbilityEffectsAnimEvent.Invoke();
            }
        }

        public void FootR()
        {

        }

        public void FootL()
        {

        }

        public void AttackFinished()
        {
            if(AttackFinishedAnimEvent != null)
            {
                AttackFinishedAnimEvent.Invoke();
            }
        }

        public void AbilityFinished()
        {
            if(AbilityFinishedAnimEvent != null)
            {
                AbilityFinishedAnimEvent.Invoke();
            }
        }
    }
}
