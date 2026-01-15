using PFGame.Animation;
using PFGame.Character;
using Sirenix.OdinInspector;
using UnityEngine;

public class PFNPC : PFCharacter
{
    [AssetsOnly]
    public NPCInitData NPCInitData;

    public override sbyte CalculateProficiencyBonus(PFProficiency proficiency, PFAttribute forcedAttribute)
    {
        // For saves use AC
        switch(proficiency)
        {
            case PFProficiency.Fortitude:
                return _characterData.FortSave;
            case PFProficiency.Reflex:
                return _characterData.ReflexSave;
            case PFProficiency.Will:
                return _characterData.WillSave;
            default:
                break;
        }

        //TODO dcrowe - Add skill proficiencies to NPCs

        return base.CalculateProficiencyBonus (proficiency, forcedAttribute);
    }

    protected override void Awake()
    {
        Unity.Assertions.Assert.IsNotNull(NPCInitData, string.Format("PFNPC::Awake - NPC {0} has null init data!", gameObject.name));
        _characterData = NPCInitData.CharacterData;

        base.Awake();

        InitializeNPC();
    }

    void InitializeNPC()
    {
        if(NPCInitData.Actions != null)
        {
            foreach (var guidRef in NPCInitData.Actions)
            {
                AddAction(guidRef.GetGuid());
            }
        }
    }
}
