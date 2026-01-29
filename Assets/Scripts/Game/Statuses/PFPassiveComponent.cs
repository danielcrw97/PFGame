
using PFGame.Character;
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
        PFCharacter _character;
        Dictionary<PassiveType, List<PassiveInstance>> _passives = new Dictionary<PassiveType, List<PassiveInstance>>();

        static List<PFEffect> _effectPool = new List<PFEffect>();

        void Awake()
        {
            _character = GetComponent<PFCharacter>();
        }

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

            passive.OnApply();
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

            passive.OnRemove();
        }

        public void AddPassiveModifiers(ref ModifierBlock modifierBlock, ModifierValidityFlags modifierValidityFLags, bool isPreview = false)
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
                    // Run any modifier application effects after we finish iterating over our passive modifiers
                    // This is because effects can remove passives (e.g. remove statuses)
                    if(modifierPassive.OnApplyEffects != null)
                    {
                        foreach(PFEffect effect in modifierPassive.OnApplyEffects)
                        {
                            _effectPool.Add(effect);
                        }
                    }
                }
            }

            if(!isPreview && _effectPool.Count > 0)
            {
                // TODO - Might need more data here
                EffectContext effectContext = new EffectContext
                {
                    Source = _character,
                    Target = new PFTarget(_character)
                };

                for (int i = 0; i < _effectPool.Count; ++i)
                {
                    PFEffect applyEffect = _effectPool[i];
                    applyEffect.ApplyEffect(ref effectContext);
                }

                _effectPool.Clear();
            }
        }
    }
}
