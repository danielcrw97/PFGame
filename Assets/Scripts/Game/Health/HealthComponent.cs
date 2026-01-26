using PFGame.Character;
using System;
using UnityEngine;

namespace PFGame.Health
{
    public class HealthComponent : MonoBehaviour
    {
        PFCharacter _characterComp;

        short _currentHealth;
        short _maxHealth;
        short _tempHP;

        bool _isDead;

        public event Action E_HealthDepleted;

        void Awake()
        {
            _characterComp = GetComponent<PFCharacter>();
        }
        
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
            _currentHealth = (short)Mathf.Max(_currentHealth - damage, 0);
            
            if (previousHealth > 0 && _currentHealth <= 0)
            {
                if(!_characterComp.IsHero())
                {
                    _isDead = true;
                }

                E_HealthDepleted?.Invoke();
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
