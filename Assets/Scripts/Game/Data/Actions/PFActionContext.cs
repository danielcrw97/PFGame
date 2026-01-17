using JetBrains.Annotations;
using PFGame.Character;
using PFGame.Health;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public struct PFActionContext
    {
        public PFCharacter Source;
        public PFTarget MainTarget;
        public List<PFTarget> AllTargets;

        public List<DamageResult> BasicDamageResults;

        public Pathfinding.Path CalculatedPath;
    }
}
