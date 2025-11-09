using PFGame.Character;
using PFGame.Dice;
using PFGame.Equipment;
using PFGame.Health;
using PFGame.Weapon;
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
        public PFCharacter Target;
        public bool IsRHAttack;
    }
    public class WeaponAttackTask : BaseTask
    {
        static readonly float _taskTimeout = 5.0f;

        WeaponAttackParams _params;

        CharacterAnimator _animator;
        NavigationComponent _navComponent;

        bool _dealtDamage = false;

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

            _animator.HitTargetEvent += DealDamage;

            sourceChar.TryGetComponent<NavigationComponent>(out _navComponent);

            _animator.TriggerWeaponAttack(true);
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
                if(!_dealtDamage)
                {
                    DealDamage();
                }

                QuitState();
                return;
            }
        }

        public override void OnExit()
        {
            base.OnExit();

            _animator.HitTargetEvent -= DealDamage;
        }

        void DealDamage()
        {
            _dealtDamage = true;

            // If the character has an equipped weapon they are most likely a player and we deal weapon damage dice
            if(GetCharacter().TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
            {
                Guid mainWeapon = equipmentComp.GetEquippedMainWeapon();
                DealDamageForWeapon(mainWeapon);
                return;
            }

            // TODO - Otherwise use action damage (for NPCs and the like)
        }

        void DealDamageForWeapon(Guid weapon)
        {
            if(GuidManagerMap.WeaponManager.TryGetGuidObject(weapon, out WeaponData weaponData))
            {
                GameDiceManager diceManager = GameManagerMap.GetManager<GameDiceManager>();
                int diceResult = diceManager.RollDice(weaponData.BaseDamage.DiceRoll);

                HealthComponent healthComp = _params.Target.GetComponent<HealthComponent>();
                healthComp.DealDamage((short)diceResult, weaponData.BaseDamage.DamageType);
            }
            else
            {
                Unity.Assertions.Assert.IsTrue(false, string.Format("WeaponAttackTask::DealDamageForWeapon - No weapon found for guid {0}", weapon.ToString()));
            }
        }
    }
}
