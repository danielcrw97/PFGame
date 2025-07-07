using Cysharp.Threading.Tasks;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
    public class GameCharacterManager : BaseGameManager
    {
        PFCharacter[] _characters;

        public override UniTask OnLoadLevel(LevelData levelData)
        {
            _characters = GameObject.FindObjectsByType<PFCharacter>(FindObjectsSortMode.None);

            return UniTask.CompletedTask;
        }

        public override void Process()
        {
            foreach(PFCharacter character in _characters)
            {
                character.UpdateCharacter();
            }
        }

        public PFCharacter[] GetCharacters()
        {
            return _characters;
        }
    }

}