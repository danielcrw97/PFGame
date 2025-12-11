using PFGame.Weapon;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Equipment
{
    public enum EquipmentSlot
    {
        RHWeapon,
        LHWeapon,

    }

    public class PFEquipmentComponent : MonoBehaviour
    {
        Dictionary<EquipmentSlot, Guid> _equipment = new Dictionary<EquipmentSlot, Guid>();

        // We set fist as the default weapon GUID - can maybe be overriden later
        Guid _defaultWeaponGuid = s_fistWeaponGuid;

        static readonly Guid s_fistWeaponGuid = Guid.Parse("2003bbcb-2fe2-40e0-b927-4ce8906a16b7");

        public Guid GetEquippedWeapon(bool offhand = false)
        {
            if (!offhand && _equipment.TryGetValue(EquipmentSlot.RHWeapon, out Guid rhWeaponGuid))
            {
                return rhWeaponGuid;
            }

            if (offhand && _equipment.TryGetValue(EquipmentSlot.LHWeapon, out Guid lhWeaponGuid))
            {
                return lhWeaponGuid;
            }

            return _defaultWeaponGuid;
        }
    }
}
