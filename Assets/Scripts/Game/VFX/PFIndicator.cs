using PFGame.Combat;
using PFGame.Navigation;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.VFX
{
    [RequireComponent(typeof(ParticleSystem))]
    public class PFIndicator : MonoBehaviour
    {
        List<ProceduralMeshGenerator> _meshGenerators = new List<ProceduralMeshGenerator>(4);
        ParticleSystem _particleSystem;

        void Awake()
        {
            GetComponentsInChildren<ProceduralMeshGenerator>(_meshGenerators);
            _particleSystem = GetComponent<ParticleSystem>();
        }

        public void Activate()
        {
            _particleSystem.Play();
        }

        public void Deactivate()
        {
            _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void SetRange(int pfRange)
        {
            float worldRange = NavigationHelpers.ConvertPFDistanceToRangeDistance(pfRange);
            foreach(var meshGenerator in _meshGenerators)
            {
                meshGenerator.outerRadius = worldRange * 2.0f;
            }
        }

        public void RefreshVFX()
        {
            foreach(var meshGenerator in _meshGenerators)
            {
                meshGenerator.GenerateMesh();
            }
        }
    }
}
