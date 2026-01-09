using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Text;

namespace PFGame.Player
{
    public struct TargetSelectionDisplayParams
    {
        public PFCharacter CurrentTarget;
        public bool IsValidTarget;
        public int SuccessPercentage;
        public byte TotalActionCost;
        public string InvalidTargetReason;
    }

    public abstract class PlayerTargetSelectionState : PlayerState
    {
        protected bool _hasInvalidTarget = false;
        protected List<TargetSelectionDisplayParams> _displayTargets = new List<TargetSelectionDisplayParams>();

        public List<TargetSelectionDisplayParams> GetSelectedTargetDisplayParams()
        {
            return _displayTargets;
        }

        public bool HasInvalidTarget()
        {
            return _hasInvalidTarget;
        }

        public override void Process()
        {
            base.Process();

            _displayTargets.Clear();
        }
    }
}
