using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Health
{
    public class HealthComponent : MonoBehaviour
    {
        short _currentHealth;
        short _maxHealth;
        short _tempHP;

        public void Init(PFCharacterData characterData)
        {
            _currentHealth = characterData.BaseHP;
            _maxHealth = characterData.BaseHP;
            _tempHP = 0;
        }

        public void ChangeHealth(short damage, DamageType damageType)
        {
            _currentHealth += damage;
        }

        public float GetNormalizedHealth()
        {
            return _maxHealth > 0 ? (_currentHealth / _maxHealth) : 1.0f;
        }
    }
}
