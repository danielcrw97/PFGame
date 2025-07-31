using Cysharp.Threading.Tasks;
using Library;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
   
    public class PFHero : PFCharacter
    {
        public PFHeroData initData;

        List<Guid> _actionBarList = new List<Guid>(10);

        protected override void Awake()
        {
            base.Awake();

            GenerateCharacterDataFromHeroData();

            BuildComponentsFromCharacterData();
        }

        protected override void Start()
        {
            base.Start();

            // TODO Right now just adding all actions to the action bar list
            // Should probably add class specific actions on free slots gained on level up
            const int actionBarListCap = 10;
            foreach (Guid guid in _actionSet)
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

        void GenerateCharacterDataFromHeroData()
        {

        }
    }
}
