using Assets.Scripts.Game.Data.Effects;
using Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    // Data driven behaviour for a PFCharacter
    public abstract class PFBehaviour
    {
    }

    public class PFBehaviourCastSpell : PFBehaviour
    {
       
    }

    public class PFBehaviourPerformWeaponAttack : PFBehaviour
    {
        public ConditionalEffect OnHitEffects;
    }
}
