using System;
using UnityEngine;

namespace PFGame.Player
{
    public struct SelectTargetParams
    {
        public Guid ActionGuid;
    }

    public class PlayerSelectTargetState : PlayerState
    {
        SelectTargetParams _params;

        public PlayerSelectTargetState(SelectTargetParams selectTargetParams)
        {
            _params = selectTargetParams;
        }

        public override bool ShouldHideHUD()
        {
            return true;
        }
    }
}
