using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "SpellSO", menuName = "Scriptable Objects/Spell/SpellSO")]
    public class SpellSO : GuidObjectSO
    {
        public SpellData SpellData;
    };
}
