using PFGame.Character;
using PFGame.Data;
using PFGame.Dice;
using PFGame.Equipment;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Splines;

namespace PFGame.Combat
{
    [Flags]
    public enum ProjectileFlags
    {
        None = 0,
        FromWeapon = 1 << 0,
    }

    public class PFProjectile : MonoBehaviour
    {
        public ParticleSystem ProjectileParticles;
        public float Speed = 15.0f;

        EffectContext _effectContext;
        EffectBlock _effects;

        Vector3 _startPos;
        Vector3 _targetPos;

        int _lerpIndex = -1;

        BezierCurve _curve;

        public void InitProjectile(EffectBlock effects, EffectContext context, PFCharacter source, PFTarget target, ProjectileFlags flags)
        {
            _effects = effects;
            _effectContext = context;

            Vector3 launchPos = source.transform.position;
            Vector3 launchDir = source.transform.forward;

            _startPos = source.GetPosHalfwayUpCharacter();

            if(context.ApplicationContext.Flags.HasFlag(EffectApplicationFlags.UseOverridePosition))
            {
                _startPos = context.ApplicationContext.OverridePos;
            }
            else if (flags.HasFlag(ProjectileFlags.FromWeapon))
            {
                // TODO dcrowe handle positioning for weapon projectiles e.g. coming from bow
            }
            else if (source.TryGetComponent<BoneHierarchy>(out BoneHierarchy boneHierarchy))
            {
                Transform boneTransform = boneHierarchy.GetBoneTransform(BoneType.LeftHand);
                if(boneTransform != null)
                {
                    _startPos = boneTransform.position;
                }
            }

            transform.position = _startPos;

            _targetPos = target.GetPosition();
            if(target.CharacterTarget)
            {
                _targetPos = target.CharacterTarget.GetPosHalfwayUpCharacter();
            }

            // TODO - Use curves for more arcs for things like arrows
            _curve = new BezierCurve(_startPos, _targetPos);

            float projectileTime = CalculateProjectileTime();

            GameLerpManager lerpManager = GameManagerMap.GetManager<GameLerpManager>();
            _lerpIndex = lerpManager.StartLerp(0.0f, 1.0f, projectileTime, UpdateProjectileLerp, FinishProjectileLerp);
        }

        void OnTriggerEnter(Collider collider)
        {
            if (_effectContext.Target.CharacterTarget == null)
                return;

            if(collider.gameObject == _effectContext.Target.CharacterTarget)
            {
                GameLerpManager lerpManager = GameManagerMap.GetManager<GameLerpManager>();
                lerpManager.CancelLerp(_lerpIndex);

                FinishProjectile();
            }
        }

        void UpdateProjectileLerp(float tValue)
        {
            Vector3 newPos = _startPos + ((_targetPos - _startPos) * tValue);
            transform.position = newPos;
        }

        void FinishProjectileLerp(float tValue)
        {
            FinishProjectile();
        }

        void FinishProjectile()
        {
            _lerpIndex = -1;

            // TODO dcrowe - do we need to pass these down?
            CheckParams checkParams = new CheckParams();

            EffectApplicationContext applicationContext = new EffectApplicationContext
            {
                OverridePos = _targetPos,
                Flags = EffectApplicationFlags.UseOverridePosition
            };

            PFCheckMaker checkMaker = new PFCheckMaker(_effectContext.Check, _effects, checkParams, _effectContext.ActionGuid, _effectContext.AllResults);
            checkMaker.ApplyEffects(in _effectContext.ActionContext, in applicationContext);

            // Apply projectile effects
            CleanupProjectile();
        }

        void ApplyEffects()
        {

        }

        float CalculateProjectileTime()
        {
            float distToTarget = (_targetPos - _startPos).magnitude;
            return distToTarget / Speed;
        }

        void CleanupProjectile()
        {
            if(ProjectileParticles)
            {
                ProjectileParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
