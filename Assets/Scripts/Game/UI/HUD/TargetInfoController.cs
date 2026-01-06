using Cysharp.Threading.Tasks.Triggers;
using PFGame.Combat;
using PFGame.PFCamera;
using PFGame.Player;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PFGame.UI
{
    public class TargetInfoController
    {
        TargetInfoView _targetInfoView;

        public TargetInfoController(TargetInfoView targetInfoView) 
        { 
            _targetInfoView = targetInfoView;
        }

        public void Init()
        {
            _targetInfoView.DisableView();
        }

        public void Process()
        {
            GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
            if(!encounterManager.IsEncounterActive())
            {
                _targetInfoView.DisableView();
                return;
            }

            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            PlayerState playerState = playerManager.GetCurrentPlayerState();
            if(playerState is not PlayerTargetSelectionState)
            {
                _targetInfoView.DisableView();
                return;
            }

            PlayerTargetSelectionState targetSelectionState = playerState as PlayerTargetSelectionState;
            List<TargetSelectionDisplayParams> selectedTargetDisplayParams = targetSelectionState.GetSelectedTargetDisplayParams();
            if(selectedTargetDisplayParams.IsNullOrEmpty())
            {
                _targetInfoView.DisableView();
                return;
            }

            // TODO display multiple with pool of these
            // TODO also optimize by not updating if character hasn't changed
            TargetSelectionDisplayParams targetSelectionDisplayParams = selectedTargetDisplayParams[0];
            if(targetSelectionDisplayParams.CurrentTarget == null)
            {
                _targetInfoView.DisableView();
                return;
            }

            GameCameraManager cameraManager = GameManagerMap.GetManager<GameCameraManager>();
            Vector3 viewportPos = cameraManager.GetMainCamera().WorldToViewportPoint(targetSelectionDisplayParams.CurrentTarget.GetPosAtTopOfCharacter());

            _targetInfoView.EnableView();
            _targetInfoView.UpdateWithParams(targetSelectionDisplayParams, viewportPos);
        }
    }
}
