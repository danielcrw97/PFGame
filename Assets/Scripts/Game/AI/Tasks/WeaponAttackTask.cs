using Data;
using PFGame.Animation;
using PFGame.Character;
using PFGame.Data;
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

        ActionData _actionData;

        WeaponAttackParams _params;
        WeaponData _weaponData;

        CharacterAnimator _animator;
        NavigationComponent _navComponent;

        PFHero _sourceHero;
        CheckResult _hitResult = CheckResult.Failure;
        bool _appliedOutcome = false;

        static EffectBlock _defaultAttackEffects;

        public WeaponAttackTask(PFCharacter character, WeaponAttackParams attackParams) : base(character)
        {
            _params = attackParams;
            Unity.Assertions.Assert.IsNotNull(_params.Target);
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.WeaponAttack;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            PFCharacter sourceChar = GetCharacter();

            _animator = sourceChar.GetComponent<CharacterAnimator>();

            _animator.HitTargetAnimEvent += ApplyOutcome;
            _animator.AttackFinishedAnimEvent += OnAttackFinished;

            sourceChar.TryGetComponent<NavigationComponent>(out _navComponent);

            GuidManagerMap.ActionManager.TryGetGuidObject(_params.ActionGuid, out _actionData);

            _animator.TriggerWeaponAttack(true);

            if(sourceChar is PFHero)
            {
                _sourceHero = (PFHero)sourceChar;

                if (sourceChar.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
                {
                    Guid mainWeapon = equipmentComp.GetEquippedWeapon();
                    GuidManagerMap.WeaponManager.TryGetGuidObject(mainWeapon, out _weaponData);
                }
                else
                {
                    Debug.LogWarning(string.Format("WeaponAttackTask::ONEnter - No equipment found for character {0}", GetCharacter().name));
                }

                _hitResult = Combat.CombatHelpers.PerformWeaponAttackRoll(_sourceHero, _params.Target, _weaponData);
            }
            else
            {
                _hitResult = Combat.CombatHelpers.PerformAttackRoll(sourceChar, _params.Target, _params.AttackBonus, _actionData.WeaponTraits);
            }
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

            _animator.HitTargetAnimEvent -= ApplyOutcome;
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

            if (_hitResult >= CheckResult.Success)
            {
                if(_sourceHero)
                {
                    DealRealWeaponDamage();
                }
                else
                {
                    DealActionDamage();
                }
            }
            else
            {
                DisplayMissText();
            }
        }

        void DealRealWeaponDamage()
        {
            // Add on dice for striking runes
            // Add other damage dice
            ApplyDamageEffect(_weaponData.BaseDamage);
        }

        void DealActionDamage()
        {
            GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
            if(_params.AttackDamageRolls != null)
            {
                foreach(DamageRoll damageRoll in _params.AttackDamageRolls)
                {
                    ApplyDamageEffect(damageRoll);
                }
            }
        }

        void ApplyDamageEffect(DamageRoll damageRoll)
        {
            PFEffectDealDamage dealDamageEffect = new PFEffectDealDamage();
            dealDamageEffect.CharacterEnum = ContextualCharacterEnum.Target;
            dealDamageEffect.DamageRoll = damageRoll;

            EffectContext effectContext = new EffectContext
            {
                Source = GetCharacter(),
                Target = new PFTarget(_params.Target)
            };
            dealDamageEffect.ApplyEffect(ref effectContext);

            DisplayDamageNumber(effectContext.DamageDealt);
        }

        void DisplayMissText()
        {
            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(_params.Target.GetPosAtTopOfCharacter(), _hitResult == CheckResult.CriticalFailure ? "Critical Miss" : "Miss", _params.Target.transform);
        }

        void DisplayDamageNumber(int damageNum)
        {
            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.DamageResult.Spawn(_params.Target.GetPosAtTopOfCharacter(), damageNum, _params.Target.transform);
        }
    }
}
