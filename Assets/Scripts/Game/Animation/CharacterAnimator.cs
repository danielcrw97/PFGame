using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using System;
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

        public event Action HitTargetEvent;
        public event Action AttackFinishedEvent;

        static readonly int _speedHash = Animator.StringToHash("Speed");
        static readonly int _inCombatHash = Animator.StringToHash("InCombat");
        static readonly int _rhAttackHash = Animator.StringToHash("RHAttack");

        void Awake()
        {
            _animator = GetComponent<Animator>();
            _character = GetComponent<PFCharacter>();
            _navComponent = GetComponent<NavigationComponent>();
        }

        public void SetAnimatorOverrides(AnimatorOverrideController overrides)
        {
            _animator.runtimeAnimatorController = overrides;
        }

        public void Process()
        {
            float currentSpeed = _navComponent.GetCurrentSpeed();
            _animator.SetFloat(_speedHash, currentSpeed);
        }

        public void SetInCombat(bool inCombat)
        {
            _animator.SetBool(_inCombatHash, inCombat);
        }

        public void TriggerWeaponAttack(bool isRightHand)
        {
            _animator.SetTrigger(_rhAttackHash);
        }

        public void Hit()
        {
            if (HitTargetEvent != null)
            {
                HitTargetEvent.Invoke();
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
            if(AttackFinishedEvent != null)
            {
                AttackFinishedEvent.Invoke();
            }
        }
    }
}
