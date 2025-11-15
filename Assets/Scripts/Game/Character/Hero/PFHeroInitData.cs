using PFGame.Character;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "PFHeroInitData", menuName = "Scriptable Objects/Character/PFHeroInitData")]
public class PFHeroInitData : SerializedScriptableObject
{
    public PFCharacterData CharacterData;
    public PFHeroData HeroData;
}
