using PFGame.Weapon;
using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/Weapons/WeaponSO")]
    public class WeaponSO : GuidObjectSO
    {
        public WeaponData WeaponData;
    }
}
