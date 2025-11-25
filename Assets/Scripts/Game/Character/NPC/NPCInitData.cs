using NUnit.Framework;
using PFGame.Health;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace PFGame.Character
{
    [CreateAssetMenu(fileName = "NPCInitData", menuName = "Scriptable Objects/Character/NPCData")]
    public class NPCInitData : ScriptableObject
    {
        public PFCharacterData CharacterData;
        public PartyRelationship InitialPartyAttitude;

        // TODO NPC specific fields
        public List<Library.SGuid> Actions;
    }
}
