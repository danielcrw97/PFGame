using Data;
using PFGame.Animation;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Health;
using PFGame.Passive;
using PFGame.Spell;
using PFGame.Status;
using PFGame.VFX;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
    // NOTE : If you add to this list, please add corresponding attribute in GetAttributeForProficiency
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
        Thievery,
        AC,
        Perception,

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

        [SerializeField, HideInPlayMode]
        PFStatusComponent _statusComponent;

        [SerializeField, HideInPlayMode]
        PFPassiveComponent _passiveComponent;

        public PFCombatComponent CombatComponent { get { return _combatComponent; }}
        public NavigationComponent NavigationComponent { get { return _navigationComponent; }}
        public PFTaskComponent TaskComponent { get {return _taskComponent; }}

        public RelationshipComponent RelationshipComponent {  get {  return _relationshipComponent; }}

        public HighlightController HighlightController { get { return _highlightController; }}

        public CharacterAnimator CharacterAnimator { get { return _characterAnimator; }}

        public HealthComponent HealthComponent {  get { return _healthComponent; } }

        public PFStatusComponent StatusComponent {  get { return _statusComponent; } }

        public CapsuleCollider CapsuleCollider {  get { return _capsuleCollider; } }

        public PFPassiveComponent PassiveComponent { get { return _passiveComponent; } }

        bool _isHero;

        protected PFCharacterData _characterData;

        protected Dictionary<Guid, int> _actionRefCount = new Dictionary<Guid, int>();
        protected List<CharacterAction> _availableActions = new List<CharacterAction>();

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

        public string GetCharacterName()
        {
            return _characterData.Name != null ? _characterData.Name.GetLocalizedString() : "Nameless";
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
        public virtual sbyte CalculateProficiencyBonus(PFProficiency proficiency, PFAttribute forcedAttribute)
        {
            return 0;
        }

        public sbyte CalculateProficiencyDC(PFProficiency proficiency)
        {
            if(proficiency == PFProficiency.AC)
            {
                return _characterData.ArmorClass;
            }

            return (sbyte)(10 + CalculateProficiencyBonus(proficiency, PFAttribute.INVALID));
        }

        public bool IsHero()
        {
            return _isHero;
        }

        public Vector3 GetPosAtTopOfCharacter()
        {
            return transform.position + (Vector3.up * _capsuleCollider.height);
        }

        public Vector3 GetPosHalfwayUpCharacter()
        {
            return transform.position + (Vector3.up * _capsuleCollider.height * 0.5f);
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

        public List<CharacterAction> GetAvailableActions()
        {
            return _availableActions;
        }

        public PFCharacterData GetData()
        {
            return _characterData;
        }

        public sbyte GetCurrentSpeed()
        {
            if (!CanMove())
                return 0;

            const int minSpeed = 5;
            const int maxSpeed = 100;

            ModifierBlock speedModifierBlock = new ModifierBlock();
            ModifierValidityFlags validityFlags = ModifierValidityFlags.Speed;

            _passiveComponent.AddPassiveModifiers(ref speedModifierBlock, validityFlags, false);

            sbyte finalSpeed = speedModifierBlock.GetResultFromModifiers(_characterData.Speed);
            return (sbyte)Mathf.Clamp(finalSpeed, minSpeed, maxSpeed);
        }

        public sbyte GetACWithModifiers()
        {
            // TODO dcrowe - Take into account item bonuses from equipment
            ModifierBlock acModifierBlock = new ModifierBlock();
            ModifierValidityFlags validityFlags = ModifierValidityFlags.AC;

            _passiveComponent.AddPassiveModifiers(ref acModifierBlock, validityFlags);

            sbyte finalAC = acModifierBlock.GetResultFromModifiers(_characterData.ArmorClass);
            return _characterData.ArmorClass;
        }

        public bool CanMove()
        {
            if (_statusComponent.StatusPreventsMovement())
                return false;

            return true;
        }

        protected void InitComponentsFromCharacterData()
        {
            HealthComponent healthComponent = gameObject.GetComponent<HealthComponent>();
            healthComponent.Init(_characterData);
        }

        protected void AddAction(Guid action, PFSpellbook spellbookSource = null, Guid spellGuid = default)
        {
            if(_actionRefCount.TryGetValue(action, out int currentAmount))
            {
                _actionRefCount[action] = currentAmount + 1;
            }
            else
            {
                _actionRefCount.Add(action, 1);
            }

            CharacterAction characterAction = new CharacterAction
            {
                ActionGuid = action,
                SpellbookSource = spellbookSource,
                SpellGuid = spellGuid
            };

            _availableActions.Add(characterAction);
        }

        protected virtual void OnDeath()
        {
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
            TryGetComponent<PFStatusComponent>(out _statusComponent);
            TryGetComponent<PFPassiveComponent>(out _passiveComponent);
        }
    }
}
