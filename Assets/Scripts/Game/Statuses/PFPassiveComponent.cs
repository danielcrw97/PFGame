
using PFGame.Data;
using PFGame.Debug;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace PFGame.Passive
{
    public struct PassiveInstance
    {
        public PFPassive Passive;
        public LocalizedString SourceName;
    }

    public class PFPassiveComponent : MonoBehaviour
    {
        Dictionary<PassiveType, List<PassiveInstance>> _passives;

        static List<PFEffect> _effectPool = new List<PFEffect>();

        public void AddPassive(PFPassive passive, LocalizedString sourceName)
        {
            PassiveInstance newInstance = new PassiveInstance
            {
                Passive = passive,
                SourceName = sourceName
            };

            if (_passives.TryGetValue(passive.GetPassiveType(), out List<PassiveInstance> passives))
            {
                passives.Add(newInstance);
            }
            else
            {
                List<PassiveInstance> passiveList = new List<PassiveInstance>();
                passiveList.Add(newInstance);

                _passives.Add(passive.GetPassiveType(), passiveList);
            }
        }

        public void RemovePassive(PFPassive passive)
        {
            if (!_passives.TryGetValue(passive.GetPassiveType(), out List<PassiveInstance> passives))
                return;

            for(int i = 0; i < passives.Count; ++i)
            {
                if (passives[i].Passive == passive)
                {
                    passives.RemoveAt(i);
                    break;
                }
            }
        }

        public void AddPassiveModifiers(ref ModifierBlock modifierBlock, ModifierValidityFlags modifierValidityFLags)
        {
            if (!_passives.TryGetValue(PassiveType.Modifier, out List<PassiveInstance> modifierPassives))
                return;

            foreach(PassiveInstance passiveInstance in modifierPassives)
            {
                PFPassive passive = passiveInstance.Passive;
                if(passive is not PFPassiveModifier)
                {
                    GameLogger.LogWarning("PFPassiveComponent::AddPassiveModifiers - Non modifier passive somehow in wrong list");
                    return;
                }

                PFPassiveModifier modifierPassive = (PFPassiveModifier)passive;
                if (modifierBlock.TryAddModifierToBlock(modifierPassive.Modifier, passiveInstance.SourceName, modifierValidityFLags))
                {
                    if(modifierPassive.OnApplyEffects != null)
                    {
                        for(int i = 0; i < modifierPassive.OnApplyEffects.Length; ++i)
                        {

                        }
                    }
                }
            }
        }
    }
}
