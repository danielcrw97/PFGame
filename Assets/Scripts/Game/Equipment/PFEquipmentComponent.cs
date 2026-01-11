using PFGame.Data;
using PFGame.Debug;
using PFGame.Serialization;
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

    public class PFEquipmentComponent : MonoBehaviour, IDynamicallyLoadedCharacter
    {
        public GuidObjectRef<WeaponSO> StartingWeapon;

        Dictionary<EquipmentSlot, Guid> _equipment = new Dictionary<EquipmentSlot, Guid>();

        PFWeapon _mainhandWeaponObject;
        PFWeapon _offhandWeaponObject;

        // We set fist as the default weapon GUID - can maybe be overriden later
        Guid _defaultWeaponGuid = s_fistWeaponGuid;

        static readonly Guid s_fistWeaponGuid = Guid.Parse("2003bbcb-2fe2-40e0-b927-4ce8906a16b7");

        public void OnFinishedLoad()
        {
            if (StartingWeapon.GetGuid() != Guid.Empty)
            {
                EquipWeapon(StartingWeapon.GetGuid(), false);
            }
        }

        public Guid GetEquippedWeaponGuid(bool offhand = false)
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

        public PFWeapon GetEquippedWeaponObject(bool offhand = false)
        {
            return offhand ? _offhandWeaponObject : _mainhandWeaponObject;
        }

        public void EquipWeapon(Guid weaponGuid, bool offhand = false)
        {
            ref readonly WeaponData weaponData = ref GuidManagerMap.WeaponManager.TryGetGuidObject(weaponGuid, out bool success);
            if(!success)
            {
                GameLogger.LogWarning(string.Format("Tried to equip weapon {0}, not valid guid", weaponGuid.ToString()));
                return;
            }

            if(weaponData.WeaponPrefab != null && weaponData.WeaponPrefab.IsValid())
            {
                
            }
        }
    }
}
