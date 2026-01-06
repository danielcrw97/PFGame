using PFGame.Spell;
using System;
using System.Collections.Generic;
using UnityEngine.Localization;

namespace PFGame.Data
{
    public struct SpellData
    {
        public GuidObjectRef<ActionSO> SpellAction;
        public SpellTraditionFlags SpellType;
        public SpellLevel BaseLevel;
    }
}
