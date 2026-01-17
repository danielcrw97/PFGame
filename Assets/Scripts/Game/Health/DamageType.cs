using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Health
{
    public enum DamageType
    {
        Untyped,

        // Physical
        Slashing,
        Piercing,
        Bludgeoning,
        Bleed,

        // Energy
        Acid,
        Cold,
        Electric,
        Fire,
        Sonic,
        Force,

        // Specialised
        Poison,
        Mental,
        Vitality,
        Void,
        Precision,

        Spirit,
        Holy,
        Unholy,

        Positive,
        Negative,

        COUNT,
    }
}
