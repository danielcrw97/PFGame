using PFGame.Character;
using PFGame.Data;
using UnityEngine;

public static class CharacterHelpers
{
    public static bool HasMonsterTrait(PFCharacter character, MonsterTraits trait)
    {
        return character.GetData().MonsterTraits.HasFlag(trait);
    }
}
