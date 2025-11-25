using NUnit.Framework;
using PFGame.Data;
using PFGame.Health;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace PFGame.Character
{
    [CreateAssetMenu(fileName = "NPCInitData", menuName = "Scriptable Objects/Character/NPCData")]
    public class NPCInitData : SerializedScriptableObject
    {
        public PFCharacterData CharacterData;
        public PartyRelationship InitialPartyAttitude;

        // TODO NPC specific fields
        public List<GuidObjectRef<ActionSO>> Actions;
    }
}
