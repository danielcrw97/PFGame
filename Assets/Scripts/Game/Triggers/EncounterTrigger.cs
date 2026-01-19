using PFGame.Character;
using PFGame.Combat;
using System.Collections.Generic;

namespace PFGame.Trigger
{
    public class EncounterTrigger : PFTrigger
    {
        public List<PFCharacter> EncounterParticipants;

        protected override void ActivateTrigger()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.StartPartyEncounterWithParticipants(EncounterParticipants);
        }
    }
}
