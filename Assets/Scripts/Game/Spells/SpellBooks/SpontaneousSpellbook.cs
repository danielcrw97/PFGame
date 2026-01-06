using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Spell
{
    public class SpontaneousSpellbook : PFSpellbook
    {
        Dictionary<SpellLevel, sbyte> _spellSlotsRemaining = new Dictionary<SpellLevel, sbyte>();

        [OdinSerialize]
        Dictionary<SpellLevel, sbyte> _spellLevelCaps = new Dictionary<SpellLevel, sbyte>();

        public override bool CanCastSpell(KnownSpell spell)
        {
            if (base.CanCastSpell(spell))
                return true;

            if (_spellSlotsRemaining.TryGetValue(spell.Level, out sbyte value))
            {
                return value > 0;
            }

            return false;
        }

        public override void OnCastSpell(KnownSpell spell)
        {
            if (spell.Level == SpellLevel.Cantrip)
                return;

            if (_spellSlotsRemaining.TryGetValue(spell.Level, out sbyte numRemaining))
            {
                _spellSlotsRemaining[spell.Level] = (sbyte)Mathf.Max(numRemaining - 1, 0);
            }
        }

        public override void Recharge()
        {
            if (_spellSlotsRemaining == null)
                _spellSlotsRemaining = new Dictionary<SpellLevel, sbyte>();


            for (int i = (int)SpellLevel.Level1; i < (int)SpellLevel.MAX; ++i)
            {
                SpellLevel spellLevel = (SpellLevel)i;

                if (_spellLevelCaps.TryGetValue(spellLevel, out sbyte spellLevelCap))
                {
                    _spellSlotsRemaining[spellLevel] = spellLevelCap;
                }
                else
                {
                    // No spells at this level so break
                    break;
                }
            }
        }
    }
}
