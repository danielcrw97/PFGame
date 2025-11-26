using PFGame.Animation;
using PFGame.Character;
using Sirenix.OdinInspector;
using UnityEngine;

public class PFNPC : PFCharacter
{
    [AssetsOnly]
    public NPCInitData NPCInitData;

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
                _availableActions.Add(guidRef.GetSGuid().SysGuid);
            }
        }
    }
}
