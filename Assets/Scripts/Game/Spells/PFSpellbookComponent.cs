using UnityEngine;

namespace PFGame.Spell
{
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
