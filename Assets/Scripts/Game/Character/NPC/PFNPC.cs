using PFGame.Character;
using Sirenix.OdinInspector;
using UnityEngine;

public class PFNPC : PFCharacter
{
    [AssetsOnly]
    public NPCInitData NPCInitData;

    protected override void Awake()
    {
        base.Awake();

        Unity.Assertions.Assert.IsNotNull(NPCInitData, string.Format("PFNPC::Awake - NPC {0} has null init data!", gameObject.name));

        // Initilaize NPC stats
        InitializeNPCStats(NPCInitData);

        BuildComponentsFromCharacterData();
    }

    void InitializeNPCStats(NPCInitData initData)
    {
        _characterData = initData.CharacterData;

        RelationshipComponent relationshipComponent = GetComponent<RelationshipComponent>();
        if(relationshipComponent)
        {
            relationshipComponent.SetRelationship(initData.InitialPartyAttitude);
        }
    }
}
