using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.Character
{
    [CreateAssetMenu(fileName = "NPCInitData", menuName = "Scriptable Objects/Character/NPCData")]
    public class NPCInitData : ScriptableObject
    {
        public PFCharacterData CharacterData;

        // TODO NPC specific fields
    }
}
