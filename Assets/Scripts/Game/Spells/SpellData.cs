using PFGame.Data;
using System;


namespace PFGame.Spell
{
    public enum SpellLevel : byte
    {
        Cantrip = 0,
        Level1 = 1,
        Level2 = 2,
        Level3 = 3,
        Level4 = 4,
        Level5 = 5,

        MAX = 5
    }

    [Flags]
    public enum SpellTraditionFlags : byte
    {
        None = 0,
        Arcane = 1 << 0,
        Primal = 1 << 1,
        Occult = 1 << 2,
        Divine = 1 << 3,
    }

    public struct KnownSpell : IEquatable<KnownSpell>
    {
        public GuidObjectRef<SpellSO> SpellGuid;
        public SpellLevel Level;

        public bool Equals(KnownSpell other)
        {
            return SpellGuid.GetGuid() == other.SpellGuid.GetGuid() &&
                Level == other.Level;
        }
    }
}
