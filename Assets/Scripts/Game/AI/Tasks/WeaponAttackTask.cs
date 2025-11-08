using PFGame.Character;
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
                QuitState();
                return;
            }
        }
    }
}
