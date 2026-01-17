using Cysharp.Threading.Tasks;
using Data;
using Library;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PFGame.Data;
using PFGame.Debug;
using PFGame.Weapon;
using System;
using System.Collections.Generic;
using PFGame.Combat;
using PFGame.Health;
using PFGame.Status;
using UnityEngine;

namespace PFGame.Character 
{
    public enum PFProficiencyRank : sbyte
    {
        Untrained = 0,
        Trained = 2,
        Expert = 4,
        Master = 6,
        Legendary = 8,
    }

    public enum PFAttribute
    {
        Strength,
        Dexterity,
        Consitution,
        Intelligence,
        Wisdom,
        Charisma,

        INVALID
    }
   
    public class PFHero : PFCharacter
    {
        public PFHeroInitData HeroInitData;

        PFHeroData _heroData;

        List<CharacterAction> _actionBarList = new List<CharacterAction>(10);
        
        
        
        protected override void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(HeroInitData, string.Format("PFHero::Awake - Hero {0} has null init data!", gameObject.name));
            _characterData = HeroInitData.CharacterData;

            _heroData = HeroInitData.HeroData;

            base.Awake();

            AddSpells();

            GenerateCharacterDataFromHeroData();
        }

        protected override void Start()
        {
            base.Start();

            // TODO Right now just adding all actions to the action bar list
            // Should probably add class specific actions on free slots gained on level up
            const int actionBarListCap = 10;
            foreach (CharacterAction characterAction in _availableActions)
            {
                _actionBarList.Add(characterAction);

                if (_actionBarList.Count >= actionBarListCap)
                    break;
            }
        }

        public List<CharacterAction> GetActionBarList()
        {
            return _actionBarList;
        }

        public override void PopulateActions()
        {
            base.PopulateActions();

            AddSkillActions();
        }

        public override sbyte CalculateProficiencyBonus(PFProficiency proficiency, PFAttribute forcedAttribute)
        {
            sbyte finalBonus = 0;
            if(_heroData.Proficiencies.TryGetValue(proficiency, out PFProficiencyRank rank))
            {
                finalBonus += (sbyte)(GetData().Level + rank);
            }

            if(forcedAttribute != PFAttribute.INVALID)
            {
                finalBonus += GetAttributeModifier(forcedAttribute);
            }
            else
            {
                finalBonus += GetAttributeModifier(GetAttributeForProficiency(proficiency));
            }

            return finalBonus;
        }

        public override void AddSkillActions()
        {
            base.AddSkillActions();

            GlobalSkillActions globalSkillActions = GlobalSOManager.GetGlobalSO<GlobalSkillActions>();

            foreach(var kvPair in globalSkillActions.SkillActions)
            {
                if (kvPair.Value == null)
                    continue;

                PFProficiencyRank profRank = PFProficiencyRank.Untrained;
                _heroData.Proficiencies.TryGetValue(kvPair.Key, out profRank);
                if (profRank == PFProficiencyRank.Untrained)
                    continue;

                foreach(var guidRef in kvPair.Value)
                {
                    AddAction(guidRef.GetGuid());
                }
            }
        }
        

        public sbyte GetAttributeModifier(PFAttribute abilityScore)
        {
            switch(abilityScore)
            {
                case PFAttribute.Strength:
                    return _heroData.AttributeBonuses.Strength;
                case PFAttribute.Dexterity:
                    return _heroData.AttributeBonuses.Dexterity;
                case PFAttribute.Consitution:
                    return _heroData.AttributeBonuses.Constitution;
                case PFAttribute.Intelligence:
                    return _heroData.AttributeBonuses.Intelligence;
                case PFAttribute.Wisdom:
                    return _heroData.AttributeBonuses.Wisdom;
                case PFAttribute.Charisma:
                    return _heroData.AttributeBonuses.Charisma;           
            }

            Unity.Assertions.Assert.IsTrue(false, "PFHero::GetAbilityModifier - Passed invalid attribute type");
            return 0;
        }

        public PFHeroData GetHeroData()
        {
            return _heroData;
        }

        void AddSpells()
        {
            if(HeroInitData.InitialSpellbook != null && HeroInitData.InitialSpellbook.GetKnownSpells() != null)
            {
                foreach(var knownSpell in HeroInitData.InitialSpellbook.GetKnownSpells())
                {
                    ref readonly SpellData spellData = ref GuidManagerMap.SpellManager.TryGetGuidObject(knownSpell.SpellGuid.GetGuid(), out bool success);
                    if(success)
                    {
                        if(spellData.SpellAction.GetGuid() == Guid.Empty)
                        {
                            GameLogger.LogWarning(string.Format("PFHero::AddSpells - Null action guid on spell info for spell %s", knownSpell.SpellGuid.ToString()));
                        }
                        else
                        {
                            AddAction(spellData.SpellAction.GetGuid(), HeroInitData.InitialSpellbook, knownSpell.SpellGuid.GetGuid());
                        }
                    }
                }

                HeroInitData.InitialSpellbook.Recharge();
            }
        }

        // Generate things like AC, saves etc from our class, feats etc
        // TODO dcrowe Right now we just load in straight from pre made data
        // Eventually we need this to be automatic for character progression
        void GenerateCharacterDataFromHeroData()
        {

        }

        static PFAttribute GetAttributeForProficiency(PFProficiency proficiency)
        {
            switch (proficiency)
            {
                case PFProficiency.SimpleWeapons:
                case PFProficiency.MartialWeapons:
                case PFProficiency.AdvancedWeapons:
                case PFProficiency.Athletics:
                    return PFAttribute.Strength;

                case PFProficiency.Acrobatics:
                case PFProficiency.Thievery:
                case PFProficiency.Stealth:
                case PFProficiency.AC:
                case PFProficiency.Reflex:
                    return PFAttribute.Dexterity;

                case PFProficiency.Fortitude:
                    return PFAttribute.Consitution;

                case PFProficiency.Arcana:
                case PFProficiency.Crafting:
                case PFProficiency.Occultism:
                case PFProficiency.Society:
                    return PFAttribute.Intelligence;

                case PFProficiency.Medicine:
                case PFProficiency.Nature:
                case PFProficiency.Survival:
                case PFProficiency.Will:
                case PFProficiency.Perception:
                    return PFAttribute.Wisdom;

                case PFProficiency.Deception:
                case PFProficiency.Diplomacy:
                case PFProficiency.Intimidation:
                case PFProficiency.Performance:
                    return PFAttribute.Charisma;

                // TODO dcrowe - Make this based on class
                case PFProficiency.Spell:
                    return PFAttribute.Charisma;

                default:
                    GameLogger.LogWarning(
                        "PFHero::GetAttributeForProficiency - Could not find attribute for given proficiency");
                    return PFAttribute.Intelligence;
            }
        }

        protected override void OnHealthDepleted(PFEffectDealDamage.DamageContext damageContext)
        {
            // Start hero dying task
            if (TryGetComponent<PFTaskComponent>(out PFTaskComponent taskComponent))
            {
                var damageTaskParams = new PFGame.AI.DyingTaskParams()
                {
                    KillingHitDamageContext = damageContext
                };
                var dyingTask = new PFGame.AI.DyingTask(damageTaskParams,GetComponent<PFCharacter>());
                taskComponent.SetNewTask(dyingTask);
                
            }
        }
        
    }
}
