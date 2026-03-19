using PFGame.Animation;
using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Health;
using PFGame.VFX;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PFGame.AI
{
    [Flags]
    public enum AbilityFlags : byte
    {
        None = 0,
        TriggerInstantly = 1 << 0,
    }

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
        public DamageRoll[] BasicDamage;
        public AbilityFlags Flags;

        public AbilityAnimationType AbilityAnimType;
        public AssetReferenceT<AnimationClip> AbilityAnim;

        public VFXSpawnInfo AbilityVFX;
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

            if(_abilityParams.Flags.HasFlag(AbilityFlags.TriggerInstantly))
            {
                ApplyOutcome();
                QuitState();
                return;
            }

            if(_abilityParams.AbilityAnim != null && !string.IsNullOrEmpty(_abilityParams.AbilityAnim.AssetGUID))
            {
                _animLoad = _abilityParams.AbilityAnim.LoadAssetAsync();
            }

            if(_abilityParams.AbilityVFX.VFXPrefab != null && !string.IsNullOrEmpty(_abilityParams.AbilityVFX.VFXPrefab.AssetGUID))
            {
                _vfxLoad = _abilityParams.AbilityVFX.VFXPrefab.LoadAssetAsync();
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
                PFCharacter source = GetCharacter();
                if(_abilityParams.AbilityVFX.CharacterSpawnEnum == ContextualCharacterEnum.Source)
                {
                    SpawnVFXForCharacter(source, _vfxLoad.Result);
                }
                else if(_actionContext.MainTarget.CharacterTarget)
                {
                    SpawnVFXForCharacter(_actionContext.MainTarget.CharacterTarget, _vfxLoad.Result);
                }
                else
                {
                    Vector3 dirToTarget = (_actionContext.MainTarget.GetPosition() - source.transform.position).normalized;
                    Quaternion rotation = Quaternion.LookRotation(dirToTarget, Vector3.up);
                    GameObject.Instantiate(_vfxLoad.Result, _actionContext.MainTarget.GetPosition(), rotation);
                }
            }

            _checkMaker.ApplyEffects(in _actionContext);
        }

        void SpawnVFXForCharacter(PFCharacter character, GameObject vfxPrefab)
        {
            Transform spawnTransform = character.transform;
            if(character.TryGetComponent<BoneHierarchy>(out BoneHierarchy bones))
            {
                Transform boneTransform = bones.GetBoneTransform(_abilityParams.AbilityVFX.CharacterSpawnBone);
                spawnTransform = boneTransform != null ? boneTransform : spawnTransform;
            }

            GameObject vfxObject = GameObject.Instantiate(_vfxLoad.Result, spawnTransform);
            vfxObject.transform.localPosition = _abilityParams.AbilityVFX.Offset;

            if(_abilityParams.AbilityVFX.Flags.HasFlag(VFXSpawnFlags.FlattenDirection))
            {
                Vector3 newLookDir = new Vector3(vfxObject.transform.forward.x, 0.0f, vfxObject.transform.forward.z);
                vfxObject.transform.rotation = Quaternion.LookRotation(newLookDir, Vector3.up);
            }
        }
    }
}
