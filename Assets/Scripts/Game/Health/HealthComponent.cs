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

        bool _isDead;

        public event Action E_HealthDepleted;
        
        public void Init(PFCharacterData characterData)
        {
            _currentHealth = characterData.BaseHP;
            _maxHealth = characterData.BaseHP;
            _tempHP = 0;
            _isDead = false;
        }

        public void DealDamage(short damage, DamageType damageType, DamageFlags flags)
        {
            if (damage < 0)
                return;
            var previousHealth = _currentHealth;
            _currentHealth -= damage;
            
            if (previousHealth > 0 && _currentHealth <= 0)
            {
                E_HealthDepleted?.Invoke();
            }
            
            if (_currentHealth <= 0)
            {
                _currentHealth = 0;
            }
        }

        public void Heal(short health)
        {
            if (health <= 0)
                return;

            _currentHealth += health;
        }

        public bool IsDead()
        {
            return _isDead;
        }

        public float GetNormalizedHealth()
        {
            return _maxHealth > 0 ? (((float)_currentHealth) / ((float)_maxHealth)) : 1.0f;
        }


    }
}
