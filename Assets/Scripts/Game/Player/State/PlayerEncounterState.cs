using UnityEngine;

namespace PFGame.Player
{
    public class PlayerEncounterState : PlayerState
    {
        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void Process()
        {
            base.Process();

            GameSelectionManager selectionManager = GameManagerMap.GetManager<GameSelectionManager>();
            RaycastHit selectionHit = selectionManager.GetSelectionHit();
        }
    }
}
