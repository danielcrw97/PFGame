using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Mathematics;

namespace PFGame.Data
{
    [System.Flags]
    public enum GeneralTraits : ulong
    {
        None = 0,
        Undead = 1 << 1,
    }

    [System.Flags]
    public enum MonsterTraits
    {
        None = 0,
        Undead = 1 << 1,
    }

    [System.Flags]
    public enum ActionTraits : ulong
    {
        None = 0,
        Attack = 1 << 1,
        Strike = 1 << 2,
        Auditory = 1 << 3,
        Concentrate = 1 << 4,
        Emotion = 1 << 5,
        Fear = 1 << 6,
        Mental = 1 << 7,
        Hostile = 1 << 8,
        Manipulate = 1 << 9,
        Healing = 1 << 10,
        Vitality = 1 << 11,
    }

    [System.Flags]
    public enum SpellTraits
    {
        None = 0,
    }

    [System.Flags]
    public enum WeaponTraits : ulong
    { 
        None = 0,
        Agile = 1 << 1,
        Finesse = 1 << 2,
        NonLethal = 1 << 3,
        Unarmed = 1 << 4,
        Reach = 1 << 5,
    }
}
