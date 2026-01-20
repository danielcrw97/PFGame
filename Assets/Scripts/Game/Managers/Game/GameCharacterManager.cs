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

        // TODO dcrowe - May need to introduce some kind of spatial collection for performance here
        public void GetCharactersWithinCone(Vector3 position, Vector3 dir, float length, float angleRad, List<PFCharacter> charactersInRange)
        {
            if (charactersInRange == null)
                return;

            GetCharactersWithinRadius(position, length, charactersInRange);

            dir.Normalize();

            for(int i = 0; i < charactersInRange.Count; ++i)
            {
                PFCharacter character = charactersInRange[i];
                Vector3 dirToCharacter = (character.transform.position - position).normalized;

                float angleDot = Vector3.Dot(dir, dirToCharacter);
                float angleToChar = Mathf.Acos(angleDot);

                if(angleToChar > angleRad)
                {
                    charactersInRange.RemoveAt(i);
                    --i;
                }
            }
        }

        public void GetCharactersWithinRadius(Vector3 position, float radius, List<PFCharacter> charactersInRange)
        {
            float radiusSq = radius * radius;
            foreach (PFCharacter character in _characters)
            {
                if((character.transform.position - position).sqrMagnitude <= radiusSq)
                {
                    charactersInRange.Add(character);
                }
            }
        }



        public PFCharacter[] GetCharacters()
        {
            return _characters;
        }
    }

}