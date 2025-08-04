using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.AI
{
    public class WeaponAttackTask : BaseTask
    {
        public WeaponAttackTask(PFCharacter character) : base(character)
        {
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.WeaponAttack;
        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void Process()
        {
            base.Process();
        }
    }
}
