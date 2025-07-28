using Library.FSM;
using UnityEngine;

namespace PFGame.Player
{
    public class PlayerState : FSMState
    {
        public virtual bool ShouldHideHUD()
        {
            return false;
        }
    }
}
