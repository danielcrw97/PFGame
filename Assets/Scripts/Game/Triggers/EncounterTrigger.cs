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
            if (!IsTriggerValid())
                return;

            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            encounterManager.StartPartyEncounterWithParticipants(EncounterParticipants);
        }

        bool IsTriggerValid()
        {
            bool hasAliveParticipant = false;
            foreach(PFCharacter character in EncounterParticipants)
            {
                if (!character.HealthComponent.IsDead())
                {
                    hasAliveParticipant = true;
                    break;
                }
            }

            if (!hasAliveParticipant)
                return false;

            return true;
        }
    }
}
