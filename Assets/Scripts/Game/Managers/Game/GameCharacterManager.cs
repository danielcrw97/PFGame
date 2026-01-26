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

        static Collider[] s_characterColliderPool = new Collider[16];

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
        public void GetCharactersWithinCone(Vector3 position, Vector3 dir, float length, float angleRad, List<PFCharacter> charactersInRange, PFCharacter ignoreChar = null)
        {
            if (charactersInRange == null)
                return;

            int numResults = Physics.OverlapSphereNonAlloc(position, length, s_characterColliderPool);

            for (int i = 0; i < numResults; ++i)
            {
                Collider characterCollider = s_characterColliderPool[i];

                if (characterCollider.gameObject.TryGetComponent<PFCharacter>(out PFCharacter character))
                {
                    if (character == ignoreChar)
                        continue;

                    Vector3 dirToCharacter = (character.transform.position - position);

                    Vector3 projectedPos = position + (dir * Vector3.Dot(dirToCharacter, dir));
                    Vector3 characterToProjectedPosDir = (projectedPos - character.transform.position).normalized;

                    Vector3 finalCheckPos = character.transform.position + (character.CapsuleCollider.radius * characterToProjectedPosDir);
                    Vector3 finalCheckDir = (finalCheckPos - position).normalized;

                    float angleDot = Vector3.Dot(dir, finalCheckDir);
                    float angleToChar = Mathf.Acos(angleDot);

                    if (angleToChar <= angleRad)
                    {
                        charactersInRange.Add(character);
                    }
                }
            }
        }

        public void GetCharactersWithinRadius(Vector3 position, float radius, List<PFCharacter> charactersInRange, PFCharacter ignoreChar = null)
        {
            if (charactersInRange == null)
                return;

            int numResults = Physics.OverlapSphereNonAlloc(position, radius, s_characterColliderPool);

            for(int i = 0; i < numResults; ++i)
            {
                Collider characterCollider = s_characterColliderPool[i];

                if(characterCollider.gameObject.TryGetComponent<PFCharacter>(out PFCharacter character))
                {
                    if (character == ignoreChar)
                        continue;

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