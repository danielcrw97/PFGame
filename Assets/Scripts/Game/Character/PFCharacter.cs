using Data;
using Library;
using NUnit.Framework;
using Pathfinding;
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
    public class PFCharacter : MonoBehaviour
    {
        [SerializeField, HideInInspector]
        PFCombatComponent _combatComponent;

        [SerializeField, HideInInspector]
        NavigationComponent _navigationComponent;

        [SerializeField, HideInInspector]
        PFTaskComponent _taskComponent;

        public PFCombatComponent CombatComponent { get { return _combatComponent; }}
        public NavigationComponent NavigationComponent { get { return _navigationComponent; }}
        public PFTaskComponent TaskComponent { get {return _taskComponent; }}

        FollowerEntity _navComp;
        bool _isHero;

        protected PFCharacterData _characterData;
        protected HashSet<Guid> _actionSet = new HashSet<Guid>();

        protected List<Guid> _availableActions = new List<Guid>();

        List<ICharacterComponent> _characterComponents = new List<ICharacterComponent>(8);

        protected virtual void Awake()
        {
            _navComp = GetComponent<FollowerEntity>();

            // Components all characters need - for high detail anyway, might be able to remove some of these for 'low lod'
            gameObject.AddComponent<HighlightController>();
            _taskComponent = gameObject.AddComponent<PFTaskComponent>();
            gameObject.AddComponent<RelationshipComponent>();

            BlockManager blockManager = GameObject.FindFirstObjectByType<BlockManager>();
            _navComp.pathfindingSettings.traversalProvider = new BlockManager.TraversalProvider(blockManager, BlockManager.BlockMode.AllExceptSelector, new List<SingleNodeBlocker>());

            _isHero = this is PFHero;

            BuildComponentsFromCharacterData();
        }

        protected virtual void Start()
        {
            GetComponents<ICharacterComponent>(_characterComponents);
            PopulateActions();
        }

        public void SetPosition(Vector3 position)
        {
            _navComp.Teleport(position);
        }

        public void UpdateCharacter()
        {
            foreach(ICharacterComponent characterComponent in _characterComponents)
            {
                characterComponent.Process();
            }
        }

        public bool IsHero()
        {
            return _isHero;
        }

        public virtual void PopulateActions()
        {
            GlobalDefaultActions defaultActions = GlobalSOManager.GetGlobalSO<GlobalDefaultActions>();
            foreach(ActionSO actionSO in defaultActions.DefaultActions)
            {
                _actionSet.Add(actionSO.Guid.SysGuid);
            }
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

        protected void BuildComponentsFromCharacterData()
        {
            HealthComponent healthComponent = gameObject.AddComponent<HealthComponent>();
            healthComponent.Init(_characterData);
        }

        void OnValidate()
        {
            TryGetComponent<PFCombatComponent>(out _combatComponent);
            TryGetComponent<NavigationComponent>(out _navigationComponent);
            TryGetComponent<PFTaskComponent>(out _taskComponent);
        }
    }
}
