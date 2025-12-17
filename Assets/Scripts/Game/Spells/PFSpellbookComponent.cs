using NUnit.Framework;
using PFGame.Debug;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Spell
{
    public abstract class PFSpellbook
    {
        protected List<KnownSpell> KnownSpells = new List<KnownSpell>();

        public void AddKnownSpell(KnownSpell spell)
        {
            if (KnownSpells.Contains(spell))
            {
                GameLogger.Log("SpontaneousSpellbook::AddKnownSpell - Tried to add already known spell.");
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
            if(spell.Level == SpellLevel.Cantrip)
            {
                return true;
            }

            return false;
        }

        public abstract void OnCastSpell(KnownSpell spell);

        public abstract void Recharge();
    }

    public class FocusSpellbook : PFSpellbook
    {
        sbyte _currentFocusPoints;
        sbyte _maxFocusPoints;

        public FocusSpellbook()
        {
            _currentFocusPoints = 1;
            _maxFocusPoints = 1;
        }

        public override bool CanCastSpell(KnownSpell spell)
        {
            if (base.CanCastSpell(spell))
                return true;

            return _currentFocusPoints > 0;
        }

        public override void Recharge()
        {
            _currentFocusPoints = _maxFocusPoints;
        }

        public override void OnCastSpell(KnownSpell spell)
        {
            if (spell.Level == SpellLevel.Cantrip)
                return;

            _currentFocusPoints = (sbyte)Mathf.Max(_currentFocusPoints - 1, 0);
        }
    }

    public class SpontaneousSpellbook : PFSpellbook
    {
        Dictionary<SpellLevel, sbyte> _spellSlotsRemaining = new Dictionary<SpellLevel, sbyte>();
        Dictionary<SpellLevel, sbyte> _spellLevelCaps = new Dictionary<SpellLevel, sbyte>();

        public override bool CanCastSpell(KnownSpell spell)
        {
            if (base.CanCastSpell(spell))
                return true;

            if(_spellSlotsRemaining.TryGetValue(spell.Level, out sbyte value))
            {
                return value > 0;
            }

            return false;
        }

        public override void OnCastSpell(KnownSpell spell)
        {
            if (spell.Level == SpellLevel.Cantrip)
                return;

            if(_spellSlotsRemaining.TryGetValue(spell.Level, out sbyte numRemaining))
            {
                _spellSlotsRemaining[spell.Level] = (sbyte)Mathf.Max(numRemaining - 1, 0);
            }
        }

        public override void Recharge()
        {
            for(int i = 0; i < (int)SpellLevel.MAX; ++i)
            {
                SpellLevel spellLevel = (SpellLevel)i;

                if(_spellLevelCaps.TryGetValue(spellLevel, out sbyte spellLevelCap))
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

    // TODO Implement
    public class PreparedSpellbook : PFSpellbook
    {
        public List<KnownSpell> PreparedSpells;

        public override void OnCastSpell(KnownSpell spell)
        {
            
        }

        public override void Recharge()
        {

        }
    }

    public class PFSpellbookComponent : MonoBehaviour
    {
        PFSpellbook _primarySpellbook;
        FocusSpellbook _focusSpells;

        public void SetPrimarySpellbook(PFSpellbook spellbook)
        {
            _primarySpellbook = spellbook;
        }

        public void SetFocusSpellbook(FocusSpellbook focusSpellbook)
        {
            _focusSpells = focusSpellbook;
        }

        // TODO Pass through spell source for spells from items for example
        public void OnCastSpell(KnownSpell knownSpell)
        {

        }
    }
}
