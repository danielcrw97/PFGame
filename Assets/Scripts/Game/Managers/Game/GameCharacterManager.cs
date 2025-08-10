using Cysharp.Threading.Tasks;
using NUnit.Framework;
using PFGame.Serialization;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
    public class GameCharacterManager : BaseGameManager
    {
        PFCharacter[] _characters;
        List<IDynamicallyLoadedCharacter> _dynamicallyLoadComponents = new List<IDynamicallyLoadedCharacter>();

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

        public override void PostLoad()
        {
            base.PostLoad();

            foreach(PFCharacter character in _characters)
            {
                character.gameObject.GetComponentsInChildren<IDynamicallyLoadedCharacter>(_dynamicallyLoadComponents);
                foreach(IDynamicallyLoadedCharacter dynamicallyLoaded in _dynamicallyLoadComponents)
                {
                    dynamicallyLoaded.OnFinishedLoad();
                }
                _dynamicallyLoadComponents.Clear();
            }
        }

        public PFCharacter[] GetCharacters()
        {
            return _characters;
        }
    }

}