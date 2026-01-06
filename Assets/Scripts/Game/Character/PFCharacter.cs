using Data;
using Library;
using NUnit.Framework;
using Pathfinding;
using PFGame.Animation;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Health;
using PFGame.Player;
using PFGame.VFX;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Pathfinding.BlockManager;

namespace PFGame.Character
{
    public enum PFProficiency : sbyte
    {
        None,
        SimpleWeapons,
        MartialWeapons,
        AdvancedWeapons,
        Fortitude,
        Reflex,
        Will,
        Spell,
        Acrobatics,
        Arcana,
        Athletics,
        Crafting,
        Deception,
        Diplomacy,
        Intimidation,
        Medicine,
        Nature,
        Occultism,
        Performance,
        Religion,
        Society,
        Stealth,
        Survival,
        Thievery
    }

    public class PFCharacter : MonoBehaviour
    {
        [SerializeField, HideInPlayMode]
        PFCombatComponent _combatComponent;

        [SerializeField, HideInPlayMode]
        NavigationComponent _navigationComponent;

        [SerializeField, HideInPlayMode]
        PFTaskComponent _taskComponent;

        [SerializeField, HideInPlayMode]
        RelationshipComponent _relationshipComponent;

        [SerializeField, HideInPlayMode]
        HighlightController _highlightController;

        [SerializeField, HideInPlayMode]
        CharacterAnimator _characterAnimator;

        [SerializeField, HideInPlayMode]
        CapsuleCollider _capsuleCollider;

        [SerializeField, HideInPlayMode]
        HealthComponent _healthComponent;

        public PFCombatComponent CombatComponent { get { return _combatComponent; }}
        public NavigationComponent NavigationComponent { get { return _navigationComponent; }}
        public PFTaskComponent TaskComponent { get {return _taskComponent; }}

        public RelationshipComponent RelationshipComponent {  get {  return _relationshipComponent; }}

        public HighlightController HighlightController { get { return _highlightController; }}

        public CharacterAnimator CharacterAnimator { get { return _characterAnimator; }}

        public HealthComponent HealthComponent {  get { return _healthComponent; } }

        bool _isHero;

        protected PFCharacterData _characterData;

        protected HashSet<Guid> _actionSet = new HashSet<Guid>();
        protected List<Guid> _availableActions = new List<Guid>();

        List<ICharacterComponent> _characterComponents = new List<ICharacterComponent>(8);

        protected virtual void Awake()
        {
            _isHero = this is PFHero;

            InitComponentsFromCharacterData();
        }

        protected virtual void Start()
        {
            GetComponents<ICharacterComponent>(_characterComponents);
            PopulateActions();
            _healthComponent.E_HealthDepleted += OnDeath;
        }

        public void UpdateCharacter()
        {
            foreach(ICharacterComponent characterComponent in _characterComponents)
            {
                characterComponent.Process();
            }
        }

        // NPCs and PCs calculate profiencies differently
        // PCs use proficiency ranks (e.g. trained) and ability bonus (e.g. strength)
        // NPCs use ranks supplied in data
        public virtual sbyte CalculateProficiencyBonus(PFProficiency proficiency)
        {
            return 0;
        }

        public sbyte CalculateProficiencyDC(PFProficiency proficiency)
        {
            return (sbyte)(10 + CalculateProficiencyBonus(proficiency));
        }

        public bool IsHero()
        {
            return _isHero;
        }

        public Vector3 GetPosAtTopOfCharacter()
        {
            return transform.position + (Vector3.up * _capsuleCollider.height);
        }

        public virtual void PopulateActions()
        {
            GlobalDefaultActions defaultActions = GlobalSOManager.GetGlobalSO<GlobalDefaultActions>();
            foreach(var actionRef in defaultActions.DefaultActions)
            {
                AddAction(actionRef.GetGuid());
            }
        }

        public virtual void AddSkillActions()
        {

        }

        public List<Guid> GetAvailableActions()
        {
            return _availableActions;
        }

        public PFCharacterData GetData()
        {
            return _characterData;
        }

        public sbyte GetCurrentSpeed()
        {
            return _characterData.Speed;
        }

        public sbyte GetCurrentAC()
        {
            return _characterData.ArmorClass;
        }

        protected void InitComponentsFromCharacterData()
        {
            HealthComponent healthComponent = gameObject.GetComponent<HealthComponent>();
            healthComponent.Init(_characterData);
        }

        protected void AddAction(Guid action)
        {
            if (_actionSet.Contains(action))
                return;

            _actionSet.Add(action);
            _availableActions.Add(action);
        }

        protected virtual void OnDeath()
        {
            Debug.Log("OnDeath was called");
            if (TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
            {
                var deathTask = new PFGame.AI.DeathTask(GetComponent<PFCharacter>());
                taskComponent.SetNewTask(deathTask);
            }
            
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.RemoveParticipant(this);
           
        }

        void OnValidate()
        {
            // TODO dcrowe - Only do these if missing
            // Might not even need this if it slows editor down, should just set on base character prefab
            TryGetComponent<PFCombatComponent>(out _combatComponent);
            TryGetComponent<NavigationComponent>(out _navigationComponent);
            TryGetComponent<PFTaskComponent>(out _taskComponent);
            TryGetComponent<HighlightController>(out _highlightController);
            TryGetComponent<RelationshipComponent>(out _relationshipComponent);
            TryGetComponent<CharacterAnimator>(out _characterAnimator);
            TryGetComponent<CapsuleCollider>(out _capsuleCollider);
            TryGetComponent<HealthComponent>(out _healthComponent);
        }
    }
}
