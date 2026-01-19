using Cysharp.Threading.Tasks;
using Data;
using NUnit.Framework;
using PFGame.Character;
using PFGame.Debug;
using PFGame.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PFGame.Party
{
    public class GamePartyManager : BaseGameManager
    {
        List<PFHero> _partyHeroes = new List<PFHero>();

        GlobalPartySettings _partySettings;

        public event Action OnPartyControlChanged;

        public override void Init()
        {
            base.Init();

            _partySettings = GlobalSOManager.GetGlobalSO<GlobalPartySettings>();
        }

        public override async UniTask OnLoadLevel(LevelData levelData)
        {
            await base.OnLoadLevel(levelData);

            if (levelData.LevelHeros.Count > 0)
            {
                for(int i = 0; i < (levelData.LevelHeros.Count < _partySettings.MaxPartySize ? levelData.LevelHeros.Count : _partySettings.MaxPartySize); ++i)
                {
                    GameObject heroObject = await levelData.LevelHeros[i].InstantiateAsync();
                    PFHero heroComp = heroObject.GetComponent<PFHero>();
                    UnityEngine.Assertions.Assert.IsNotNull(heroComp);

                    Vector2 formationOffset = _partySettings.PartyFormations[i];
                    Vector3 desiredSpawnPos = levelData.SpawnPosition + new Vector3(formationOffset.x, 0.0f, formationOffset.y);

                    Unity.Assertions.Assert.IsNotNull(AstarPath.active, string.Format("GamePartyManager::OnLoadLevel - Null AStarPath, scene {0} needs AStar graph set up.", levelData.name));
                    Vector3 modifiedPos = (Vector3)AstarPath.active.GetNearest(desiredSpawnPos).position;

                    heroComp.NavigationComponent.Teleport(modifiedPos);
                    heroComp.transform.rotation = Quaternion.LookRotation(levelData.SpawnFacingDir, Vector3.up);

                    PFPartyMember partyComp = heroObject.AddComponent<PFPartyMember>();
                    partyComp.AddToParty((sbyte)i);

                    _partyHeroes.Add(heroComp);
                }
            }
        }

        public bool HasControlledPartyMember()
        {
            foreach (PFHero hero in _partyHeroes)
            {
                if (hero.TryGetComponent<PFPartyMember>(out PFPartyMember partyMember) && partyMember.IsControlled())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetNumControlledPartyMembers()
        {
            int numControlled = 0;
            foreach (PFHero hero in _partyHeroes)
            {
                if (hero.TryGetComponent<PFPartyMember>(out PFPartyMember partyMember) && partyMember.IsControlled())
                {
                    ++numControlled;
                }
            }

            return numControlled;
        }

        public void GetOrderedControlledPartyMembers(ref List<PFHero> orderedPartyMembers)
        {
            orderedPartyMembers.Clear();

            foreach(PFHero hero in _partyHeroes)
            {
                if(hero.TryGetComponent<PFPartyMember>(out PFPartyMember partyMember) && partyMember.IsControlled())
                {
                    orderedPartyMembers.Add(hero);
                }
            }
        }

        public void ControlEntireParty()
        {
            foreach(PFHero hero in _partyHeroes)
            {
                if (hero.TryGetComponent<PFPartyMember>(out PFPartyMember partyMember))
                {
                    partyMember.SetControlled(true);
                }
            }

            InvokePartyControlChanged();
        }

        public void ControlCharacter(PFCharacter character)
        {
            if(character == null)
            {
                ClearPartyControl();
            }
            else
            {
                ClearPartyControl();

                if (character.TryGetComponent<PFPartyMember>(out PFPartyMember _partyMember))
                {
                    _partyMember.SetControlled(true);
                }
                else
                {
                    GameLogger.LogError(string.Format("GamePartyManager::SelectCharacter - Tried to select character {0} that does not have party member component", character.GetData().Name));
                }
            }

            InvokePartyControlChanged();
        }

        public void InvokePartyControlChanged()
        {
            OnPartyControlChanged.Invoke();
        }

        public bool IsInParty(PFCharacter character)
        {
            if(character.IsHero())
            {
                return _partyHeroes.Contains((PFHero)character);
            }

            return false;
        }

        public ref readonly List<PFHero> GetPartyMembers()
        {
            return ref _partyHeroes;
        }

        public void ClearPartyControl()
        {
            foreach (PFHero hero in _partyHeroes)
            {
                if (hero.TryGetComponent<PFPartyMember>(out PFPartyMember partyMember))
                {
                    partyMember.SetControlled(false);
                }
            }
        }
    }
}
