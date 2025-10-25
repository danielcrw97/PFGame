using PFGame.Character;
using UnityEngine;

[CreateAssetMenu(fileName = "PFHeroInitData", menuName = "Scriptable Objects/Character/PFHeroInitData")]
public class PFHeroInitData : ScriptableObject
{
    public PFCharacterData CharacterData;
    public PFHeroData HeroData;
}
