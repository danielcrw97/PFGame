using PFGame.Combat;
using UnityEngine;

namespace PFGame.Player
{
    public class PlayerWaitForTurnState : PlayerState
    {
        public override void Process()
        {
            base.Process();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if (encounterManager.IsPlayersTurn())
            {
                ReturnToDefaultState();
                return;
            }
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.WaitForTurn;
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override PlayerUIModel GetUIModel()
        {
            return new PlayerUIModel
            {
                HideCharacterHUD = true
            };
        }
    }
}
