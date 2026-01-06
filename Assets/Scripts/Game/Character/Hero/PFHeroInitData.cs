using PFGame.Character;
using PFGame.Spell;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "PFHeroInitData", menuName = "Scriptable Objects/Character/PFHeroInitData")]
public class PFHeroInitData : SerializedScriptableObject
{
    public PFCharacterData CharacterData;
    public PFHeroData HeroData;
    public PFSpellbook InitialSpellbook;
}
