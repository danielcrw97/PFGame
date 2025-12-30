using PFGame.Spell;
using System;
using System.Collections.Generic;
using System.Text;

namespace PFGame.Data
{
    public struct CharacterAction : IEquatable<CharacterAction>
    {
        public Guid ActionGuid;
        public PFSpellbook SpellbookSource;
        public Guid SpellGuid;

        public CharacterAction(Guid actionGuid)
        {
            ActionGuid = actionGuid;
            SpellbookSource = null;
            SpellGuid = Guid.Empty;
        }

        public bool Equals(CharacterAction other)
        {
            return ActionGuid == other.ActionGuid && 
                SpellbookSource == other.SpellbookSource &&
                SpellGuid == other.SpellGuid;
        }
    }
}
