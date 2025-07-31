using Library;
using PFGame.AI;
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
        public abstract BaseTask CreateTaskFromBehaviour(PFActionContext context);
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

    public class PFBehaviourPerformWeaponAttack : PFBehaviour
    {
        public override BaseTask CreateTaskFromBehaviour(PFActionContext context)
        {
            if(context.MainTarget)
            {
                Vector3 desiredPos = context.MainTarget.transform.position;
                return new MoveToPositionTask(context.Source, desiredPos);
            }

            return null;
        }
    }
}
