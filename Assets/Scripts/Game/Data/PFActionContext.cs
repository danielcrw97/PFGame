using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public struct PFActionContext
    {
        public Guid ActionGuid;
        public PFCharacter Source;
        public PFTarget MainTarget;
        public List<PFTarget> ExtraTargets;

        public Pathfinding.Path CalculatedPath;
    }
}
