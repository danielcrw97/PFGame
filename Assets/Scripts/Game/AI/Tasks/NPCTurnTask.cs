using PFGame.Character;
using PFGame.Combat;
using UnityEngine;

namespace PFGame.AI
{
    public class NPCTurnTask : BaseTask
    {
        PFNPC _npcCharacter;

        const float _turnTimeout = 10.0f;

        public NPCTurnTask(PFCharacter character) : base(character)
        {
            Unity.Assertions.Assert.IsTrue(character is PFNPC, "NPCTurnTask added for non NPC");
            _npcCharacter = (PFNPC)character;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.NPCTaskTurn;
        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnExit()
        {
            base.OnExit();

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(encounterManager.GetActiveCharacter() == _npcCharacter)
            {
                encounterManager.EndCurrentTurn();
            }
        }

        public override void Process()
        {
            base.Process();

            if(_timeInState >= _turnTimeout)
            {
                SwitchToState(new IdleTask(GetCharacter()));
                return;
            }
        }
    }

}