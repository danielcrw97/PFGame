using Data;
using PFGame.Data;
using PFGame.Debug;
using UnityEngine;

namespace PFGame.VFX
{
    public class GameVFXManager : BaseGameManager
    {
        PFIndicator _coneIndicator;

        public PFIndicator ConeIndicator => _coneIndicator;

        public override void Init()
        {
            base.Init();

            GlobalIndicatorsData globalIndicators = GlobalSOManager.GetGlobalSO<GlobalIndicatorsData>();

            GameObject coneGO = GameObject.Instantiate(globalIndicators.ConeIndicatorPrefab);
            if (!coneGO.TryGetComponent<PFIndicator>(out _coneIndicator))
                GameLogger.LogWarning("GameVFXManager::Init - No indicator component found for cone indicator.");
            _coneIndicator.Deactivate();
        }

        public override void Process()
        {
            base.Process();
        }
    }
}
