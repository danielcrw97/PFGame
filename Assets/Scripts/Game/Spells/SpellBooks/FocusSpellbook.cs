using UnityEngine;

namespace PFGame.Spell
{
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
}
