using NUnit.Framework;
using PFGame.Character;
using PFGame.Party;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Trigger
{

    [Flags]
    public enum TriggerTypes
    {
        None = 0,
        PartyEnters = 1 << 0,
        PlayerEnters = 1 << 1,
    }

    public abstract class PFTrigger : MonoBehaviour
    {
        public TriggerTypes TriggerTypes;

        List<PFHero> _containedHeros = new List<PFHero>();

        void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent<PFCharacter>(out PFCharacter character))
            {
                if(character.IsHero())
                {
                    GamePartyManager partyManager = GameManagerMap.GetManager<GamePartyManager>();
                    if(partyManager.IsInParty(character) && TriggerTypes.HasFlag(TriggerTypes.PartyEnters))
                    {
                        ActivateTrigger();
                    }
                }
            }
        }

        protected abstract void ActivateTrigger();
    }
}
