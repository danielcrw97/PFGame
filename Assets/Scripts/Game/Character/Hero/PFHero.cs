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

        List<Guid> _actionBarList = new List<Guid>();

        protected override void Awake()
        {
            base.Awake();

            GenerateCharacterDataFromHeroData();
        }

        protected override void Start()
        {
            base.Start();

            foreach (Guid guid in _actionSet)
            {
                _actionBarList.Add(guid);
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
