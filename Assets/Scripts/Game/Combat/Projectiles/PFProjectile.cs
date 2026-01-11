using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Equipment;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PFGame.Combat
{
    public class PFProjectile : MonoBehaviour
    {
        PFEffect[] _effects;

        public void InitProjectile(PFEffect[] effects, PFCharacter source, PFTarget target)
        {
            _effects = effects;

            Vector3 launchPos = source.transform.position;
            Vector3 launchDir = source.transform.forward;

            // TODO dcrowe handle non weapon projectiles here - spells, thrown etc
            if(!source.IsHero())
            {
                // TODO dcrowe - Handle NPC projectiles
            }
            else if(source.TryGetComponent<PFEquipmentComponent>(out PFEquipmentComponent equipmentComp))
            {
                equipmentComp.GetEquippedWeaponGuid();
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            
        }

        void FinishProjectile()
        {

        }


        void CleanupProjectile()
        {
            Destroy(this.gameObject);
        }
    }
}
