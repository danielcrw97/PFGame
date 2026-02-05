using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PFGame.Data;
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

        public event Action<PFDamageEffect.DamageContext> E_HealthDepleted;
        public event Action<PFDamageEffect.DamageContext> E_DamageDealt;
        public event Action E_HealthRestored;
        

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

        public void DealDamage(PFDamageEffect.DamageContext damageContext)
        {
            if (damageContext.DamageAmount < 0)
                return;
            var previousHealth = _currentHealth;
            _currentHealth -= (short)damageContext.DamageAmount;
            E_DamageDealt?.Invoke(damageContext);
            if (previousHealth > 0 && _currentHealth <= 0)
            {
                E_HealthDepleted?.Invoke(damageContext);
            }
            
            if (_currentHealth <= 0)
            {
                _currentHealth = 0;
            }
            
            
        }

        public void Heal(short health)
        {
            _currentHealth += health;
            if (_currentHealth > _maxHealth)
            {
                _currentHealth = _maxHealth;
            }
            E_HealthRestored?.Invoke();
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
