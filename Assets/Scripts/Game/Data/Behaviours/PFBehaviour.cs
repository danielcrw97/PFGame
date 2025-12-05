using Library;
using PFGame.AI;
using PFGame.Health;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public struct PFBehaviourContext
    {
        
    }

    // Data driven behaviour for a PFCharacter
    public abstract class PFBehaviour
    {
        public abstract BaseTask CreateTaskFromBehaviour(PFActionContext context, Guid actionGuid);
    }

    /*
    public class PFBehaviourCastSpell : PFBehaviour
    {

        public override BaseTask CreateTaskFromBehaviour()
        {
            throw new NotImplementedException();
        }
    }
    */

    public class PFBehaviourMoveToLocation : PFBehaviour
    {
        public override BaseTask CreateTaskFromBehaviour(PFActionContext context, Guid actionGuid)
        {
            if(context.CalculatedPath != null)
            {
                return new MoveDownPathTask(context.Source, context.CalculatedPath);
            }

            return new MoveToPositionTask(context.Source, context.MainTarget.Position);
        }
    }

    public class PFBehaviourPerformWeaponAttack : PFBehaviour
    {
        public bool IsNPCAttack;

        [ShowIf("IsNPCAttack")]
        public sbyte BaseAttackBonus;
        [ShowIf("IsNPCAttack")]
        public List<DamageRoll> BaseAttackDamages;

        public override BaseTask CreateTaskFromBehaviour(PFActionContext context, Guid actionGuid)
        {
            if(context.MainTarget.CharacterTarget)
            {
                WeaponAttackParams attackParams = new WeaponAttackParams
                {
                    ActionGuid = actionGuid,
                    Target = context.MainTarget.CharacterTarget,
                    AttackBonus = BaseAttackBonus,
                    AttackDamageRolls = BaseAttackDamages,
                    IsRHAttack = true
                };

                return new WeaponAttackTask(context.Source, attackParams);
            }

            return null;
        }
    }
}
