using Cysharp.Threading.Tasks;
using Data;
using Library;
using NUnit.Framework;
using PFGame.Data;
using System;
using System.Collections.Generic;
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

    public enum AttributeScore
    {
        Strength,
        Dexterity,
        Consitution,
        Intelligence,
        Wisdom,
        Charisma
    }
   
    public class PFHero : PFCharacter
    {
        public PFHeroInitData HeroInitData;

        PFHeroData _heroData;

        List<Guid> _actionBarList = new List<Guid>(10);

        protected override void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(HeroInitData, string.Format("PFHero::Awake - Hero {0} has null init data!", gameObject.name));
            _characterData = HeroInitData.CharacterData;

            _heroData = HeroInitData.HeroData;

            base.Awake();

            GenerateCharacterDataFromHeroData();
        }

        protected override void Start()
        {
            base.Start();

            // TODO Right now just adding all actions to the action bar list
            // Should probably add class specific actions on free slots gained on level up
            const int actionBarListCap = 10;
            foreach (Guid guid in _availableActions)
            {
                _actionBarList.Add(guid);

                if (_actionBarList.Count >= actionBarListCap)
                    break;
            }
        }

        public List<Guid> GetActionBarList()
        {
            return _actionBarList;
        }

        public override void PopulateActions()
        {
            base.PopulateActions();

            AddSkillActions();
        }

        public override sbyte CalculateProficiencyBonus(PFProficiency proficiency)
        {
            sbyte finalBonus = 0;
            if(_heroData.Proficiencies.TryGetValue(proficiency, out PFProficiencyRank rank))
            {
                finalBonus += (sbyte)(GetData().Level + rank);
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

        public sbyte GetAttributeModifier(AttributeScore abilityScore)
        {
            switch(abilityScore)
            {
                case AttributeScore.Strength:
                    return _heroData.AttributeBonuses.Strength;
                case AttributeScore.Dexterity:
                    return _heroData.AttributeBonuses.Dexterity;
                case AttributeScore.Consitution:
                    return _heroData.AttributeBonuses.Constitution;
                case AttributeScore.Intelligence:
                    return _heroData.AttributeBonuses.Intelligence;
                case AttributeScore.Wisdom:
                    return _heroData.AttributeBonuses.Wisdom;
                case AttributeScore.Charisma:
                    return _heroData.AttributeBonuses.Charisma;           
            }

            Unity.Assertions.Assert.IsTrue(false, "PFHero::GetAbilityModifier - Passed invalid attribute type");
            return 0;
        }

        public PFHeroData GetHeroData()
        {
            return _heroData;
        }

        // Generate things like AC, saves etc from our class
        void GenerateCharacterDataFromHeroData()
        {

        }
    }
}
