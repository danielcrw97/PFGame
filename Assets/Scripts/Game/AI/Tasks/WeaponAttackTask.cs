using Data;
using PFGame.Animation;
using PFGame.Character;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Dice;
using PFGame.Equipment;
using PFGame.Health;
using PFGame.Weapon;
using RPGCharacterAnims.Lookups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.AI
{
    public struct WeaponAttackParams
    {
        public Guid ActionGuid;
        public PFCharacter Target;
        public sbyte AttackBonus;
        public List<DamageRoll> AttackDamageRolls;
        public bool IsRHAttack;
    }

    public class WeaponAttackTask : BaseTask
    {
        static readonly float _taskTimeout = 5.0f;

        PFActionContext _actionContext;

        WeaponAttackParams _params;

        CharacterAnimator _animator;
        NavigationComponent _navComponent;

        bool _appliedOutcome = false;

        PFCheckMaker _checkMaker;

        List<ConditionalEffect> _critHitEffects = new List<ConditionalEffect>();
        List<ConditionalEffect> _hitEffects = new List<ConditionalEffect>();

        public WeaponAttackTask(PFCharacter character, in PFActionContext actionContext, WeaponAttackParams attackParams) : base(character)
        {
            _params = attackParams;
            _actionContext = actionContext;
            Unity.Assertions.Assert.IsNotNull(_params.Target);
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.WeaponAttack;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _critHitEffects.Clear();
            _hitEffects.Clear();

            PFCharacter sourceChar = GetCharacter();

            _animator = sourceChar.GetComponent<CharacterAnimator>();

            _animator.AbilityEffectsAnimEvent += ApplyOutcome;
            _animator.AttackFinishedAnimEvent += OnAttackFinished;

            sourceChar.TryGetComponent<NavigationComponent>(out _navComponent);

            _animator.TriggerWeaponAttack(true);

            PFProficiency weaponProficiency = PFProficiency.SimpleWeapons;
            WeaponTraits weaponTraits = WeaponTraits.None;
            WeaponType weaponType = WeaponType.Melee;
            if (sourceChar is PFHero)
            {
                if (sourceChar.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
                {
                    Guid mainWeapon = equipmentComp.GetEquippedWeaponGuid();
                    ref readonly WeaponData weaponData = ref GuidManagerMap.WeaponManager.TryGetGuidObject(mainWeapon, out bool success);
                    if(success)
                    {
                        AddDamageEffectsForRoll(weaponData.BaseDamage);
                        weaponProficiency = WeaponHelpers.GetProficiencyForWeapon(weaponData);
                        weaponTraits = weaponData.WeaponTraits;
                        weaponType = weaponData.WeaponType;
                    }
                }
                else
                {
                    GameLogger.LogWarning(string.Format("WeaponAttackTask::ONEnter - No equipment found for character {0}", GetCharacter().name));
                }
            }
            else
            {
                weaponProficiency = PFProficiency.MartialWeapons;

                ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.GetGuidObject(_params.ActionGuid);
                weaponTraits = actionData.WeaponTraits;

                if(_params.AttackDamageRolls != null)
                {
                    foreach (DamageRoll damageRoll in _params.AttackDamageRolls)
                    {
                        AddDamageEffectsForRoll(damageRoll);
                    }
                }
            }

            EffectBlock effectBlock = new EffectBlock
            {
                CritSuccessEffects = _critHitEffects,
                SuccessEffects = _hitEffects
            };

            PFCheck hitCheck = new PFCheck
            {
                CheckProficiency = weaponProficiency,
                DCProficiency = PFProficiency.AC,
                CharacterToPerformCheck = ContextualCharacterEnum.Source,
            };

            _checkMaker = new PFCheckMaker(hitCheck, in effectBlock, new CheckParams
            {
                WeaponType = weaponType,
                WeaponTraits = weaponTraits,
                ForceProfModifier = !sourceChar.IsHero(),
                ForcedProfModifier = _params.AttackBonus
            }, _params.ActionGuid);

            _checkMaker.MakeCheck(_actionContext);
        }

        public override void Process()
        {
            base.Process();

            PFCharacter sourceChar = GetCharacter();
            if (_navComponent)
            {
                Vector3 desiredForward = (_params.Target.transform.position - sourceChar.transform.position).normalized;
                _navComponent.UpdateRotationTowards(desiredForward);
            }

            if (_timeInState > _taskTimeout)
            {
                if(!_appliedOutcome)
                {
                    ApplyOutcome();
                }

                QuitState();
                return;
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            _animator.AbilityEffectsAnimEvent -= ApplyOutcome;
            _animator.AttackFinishedAnimEvent -= OnAttackFinished;
        }

        void OnAttackFinished()
        {
            if(!_appliedOutcome)
            {
                ApplyOutcome();
            }

            QuitState();
        }

        void ApplyOutcome()
        {
            _appliedOutcome = true;

            // TODO dcrowe - Check for any effects here!
            // For example, imagine a two action attack that does an extra d6 of damage
            // Or an attack that still does a bit of damage on miss
            // We'd do that here instead of the default effect - dealing weapon damage
            // This is so we don't have to setup effects for every attack, but can still have special behaviours

            _checkMaker.ApplyEffects(in _actionContext);

            if(_checkMaker.TryGetResultsForTarget(_actionContext.MainTarget) <= CheckResult.Failure)
            {
                DisplayMissText();
            }
        }

        void AddDamageEffectsForRoll(DamageRoll damageRoll)
        {
            ConditionalEffect conditionalEffect = new ConditionalEffect();
            PFEffectDealDamage dealDamageEffect = new PFEffectDealDamage();
            dealDamageEffect.CharacterEnum = ContextualCharacterEnum.Target;
            dealDamageEffect.DamageRoll = damageRoll;
            conditionalEffect.Effect = dealDamageEffect;

            ConditionalEffect conditionalCritEffect = new ConditionalEffect();
            PFEffectDealDamage critDamageEffect = new PFEffectDealDamage();
            critDamageEffect.CharacterEnum = ContextualCharacterEnum.Target;
            critDamageEffect.DamageRoll = damageRoll;
            critDamageEffect.DamageFlags = critDamageEffect.DamageFlags | DamageFlags.DealDouble;
            conditionalCritEffect.Effect = critDamageEffect;

            _hitEffects.Add(conditionalEffect);
            _critHitEffects.Add(conditionalCritEffect);
        }

        void DisplayMissText()
        {
            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(_params.Target.GetPosAtTopOfCharacter(), _checkMaker.TryGetResultsForTarget(_actionContext.MainTarget) == CheckResult.CriticalFailure ? "Critical Miss" : "Miss", _params.Target.transform);
        }
    }
}
