using PFGame.Animation;
using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Health;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PFGame.AI
{
    public enum AbilityAnimationType
    {
        Ability,
        CastSpell,
        CastSpellProjectile,
    }

    public struct AbilityParams
    {
        public Guid ActionGuid;
        public PFCheck AbilityCheck;
        public EffectBlock EffectBlock;
        public AbilityAnimationType AbilityAnimType;
        public AssetReferenceT<AnimationClip> AbilityAnim;
        public AssetReferenceGameObject VFXPrefab;
        public DamageRoll[] BasicDamage;
    }

    // Task used to perform most generic spells/actions
    // Will generally perform an animation, roll a check, and trigger some effects on a animation event
    public class AbilityTask : BaseTask
    {
        PFActionContext _actionContext;
        AbilityParams _abilityParams;

        PFCheckMaker _checkMaker;

        CharacterAnimator _characterAnimator;

        bool _appliedOutcome = false;

        AsyncOperationHandle<AnimationClip> _animLoad;
        AsyncOperationHandle<GameObject> _vfxLoad;

        List<DamageResult> _basicDamageResult;

        bool _triggeredAnims;

        const float _abilityTimeout = 7.5f;

        public AbilityTask(PFCharacter source, in AbilityParams abilityParams, in PFActionContext actionContext)
            : base(source)
        {
            _actionContext = actionContext;
            _abilityParams = abilityParams;
            _triggeredAnims = false;

            _checkMaker = new PFCheckMaker(in _abilityParams.AbilityCheck, in _abilityParams.EffectBlock, new CheckParams(), _abilityParams.ActionGuid);
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.Ability;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _checkMaker.MakeCheck(_actionContext);

            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            if(_abilityParams.BasicDamage != null)
            {
                _basicDamageResult = new List<DamageResult>(_abilityParams.BasicDamage.Length);
                foreach(DamageRoll roll in _abilityParams.BasicDamage)
                {
                    _basicDamageResult.Add(new DamageResult {
                        DamageType = roll.DamageType,
                        DamageAmount = diceManager.RollDice(roll.DiceRoll, out int o_diceNumber)
                    });
                }
                _actionContext.BasicDamageResults = _basicDamageResult;

            }

            if(_abilityParams.AbilityAnim != null && !string.IsNullOrEmpty(_abilityParams.AbilityAnim.AssetGUID))
            {
                _animLoad = _abilityParams.AbilityAnim.LoadAssetAsync();
            }

            if(_abilityParams.VFXPrefab != null && !string.IsNullOrEmpty(_abilityParams.VFXPrefab.AssetGUID))
            {
                _vfxLoad = _abilityParams.VFXPrefab.LoadAssetAsync();
            }

            _characterAnimator = GetCharacter().CharacterAnimator;
            if(_characterAnimator)
            {
                _characterAnimator.AbilityEffectsAnimEvent += ApplyOutcome;
                _characterAnimator.AbilityFinishedAnimEvent += AbilityAnimFinished;
            }
        }

        public override void Process()
        {
            base.Process();

            PFCharacter sourceCharacter = GetCharacter();
            if (sourceCharacter.NavigationComponent)
            {
                Vector3 desiredForward = (_actionContext.MainTarget.Position - sourceCharacter.transform.position).normalized;
                sourceCharacter.NavigationComponent.UpdateRotationTowards(desiredForward);
            }

            if (_timeInState >= _abilityTimeout)
            {
                QuitState();
                return;
            }

            if (_animLoad.IsValid() && !_animLoad.IsDone)
                return;

            if (_vfxLoad.IsValid() && !_vfxLoad.IsDone)
                return;

            if(!_triggeredAnims)
            {
                TriggerAnims();
            }
        }

        void TriggerAnims()
        {
            CharacterAnimator animator = GetCharacter().CharacterAnimator;
            if (_animLoad.IsValid())
            {
                AnimationClip abilityClip = _animLoad.Result;

                if (animator && abilityClip)
                {
                    animator.SetAbilityOverride(abilityClip);
                }

                _triggeredAnims = true;
            }

            if (animator)
            {
                animator.TriggerAbility();
            }

            _triggeredAnims = true;
        }

        public override void OnExit()
        {
            base.OnExit();

            if (!_appliedOutcome)
            {
                ApplyOutcome();
            }

            if(_animLoad.IsValid())
            {
                _animLoad.Release();
            }

            if(_vfxLoad.IsValid())
            {
                _vfxLoad.Release();
            }

            if (_characterAnimator)
            {
                _characterAnimator.AbilityEffectsAnimEvent -= ApplyOutcome;
                _characterAnimator.AbilityFinishedAnimEvent -= AbilityAnimFinished;
            }
        }

        void AbilityAnimFinished()
        {
            QuitState();
        }

        void ApplyOutcome()
        {
            _appliedOutcome = true;

            if(_vfxLoad.IsValid() && _vfxLoad.IsDone)
            {
                GameObject.Instantiate(_vfxLoad.Result, _actionContext.MainTarget.GetPosition(), Quaternion.identity);
            }

            _checkMaker.ApplyEffects(in _actionContext);
        }
    }
}
