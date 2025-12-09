using PFGame.Character;
using PFGame.Data;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace PFGame.AI
{
    public struct AbilityParams
    {
        public Guid ActionGuid;
        public PFCheck AbilityCheck;
        public AssetReferenceT<AnimationClip> AbilityAnim;
    }

    // Task used to perform most generic spells/actions
    // Will generally perform an animation, roll a check, and trigger some effects on a animation event
    public class AbilityTask : BaseTask
    {
        PFActionContext _actionContext;
        AbilityParams _abilityParams;

        public AbilityTask(PFCharacter source, in AbilityParams abilityParams, in PFActionContext actionContext)
            : base(source)
        {
            _actionContext = actionContext;
            _abilityParams = abilityParams;
        }

        public override PFTaskType GetTaskType()
        {
            return PFTaskType.Ability;
        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void Process()
        {
            base.Process();
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
