using PFGame.Debug;
using Sirenix.Serialization;
using System.Collections.Generic;

namespace PFGame.Spell
{
    public abstract class PFSpellbook
    {
        [OdinSerialize]
        protected List<KnownSpell> KnownSpells = new List<KnownSpell>();

        public void AddKnownSpell(KnownSpell spell)
        {
            if (KnownSpells.Contains(spell))
            {
                GameLogger.Log("PFSpellbook::AddKnownSpell - Tried to add already known spell.");
                return;
            }

            KnownSpells.Add(spell);
        }

        public void RemoveKnownSpell(KnownSpell spell)
        {
            KnownSpells.Remove(spell);
        }

        public virtual bool CanCastSpell(KnownSpell spell)
        {
            if (spell.Level == SpellLevel.Cantrip)
            {
                return true;
            }

            return false;
        }

        public virtual List<KnownSpell> GetKnownSpells()
        {
            return KnownSpells;
        }

        public abstract void OnCastSpell(KnownSpell spell);

        public abstract void Recharge();
    }
}
