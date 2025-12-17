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

        MAX = 3
    }

    public enum SpellType
    {
        Arcane,
        Primal,
        Occult,
        Divine
    }

    public struct KnownSpell : IEquatable<KnownSpell>
    {
        public Guid SpellActionGuid;
        public SpellLevel Level;

        public bool Equals(KnownSpell other)
        {
            return SpellActionGuid == other.SpellActionGuid &&
                Level == other.Level;
        }
    }

    public struct SpellData
    {
        public SpellLevel BaseLevel;
        public SpellType SpellType;
    }
}
