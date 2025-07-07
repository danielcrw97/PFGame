using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PFGame.Character
{
   
    public class PFHero : PFCharacter
    {
        public PFHeroData initData;

        protected override void Awake()
        {
            base.Awake();

            GenerateCharacterDataFromHeroData();
        }

        protected override void Start()
        {
            base.Start();
        }

        void GenerateCharacterDataFromHeroData()
        {

        }
    }
}
