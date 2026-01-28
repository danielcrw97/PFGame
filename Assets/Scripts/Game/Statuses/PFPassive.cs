using UnityEngine;

namespace PFGame.Status
{
    public abstract class PFPassive
    {
        public abstract void OnApply();

        public abstract void OnRemove();

        public virtual void OnTurnStart() { }

        public virtual void OnTurnEnd() { }
    }


    public class PFPassiveAddStatus
    {

    }

}
