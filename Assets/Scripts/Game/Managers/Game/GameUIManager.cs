using Data;
using PFGame.Data;
using PFGame.Player;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PFGame.UI
{
    public enum CursorType
    {
        Default,
        SelectTarget,
        InvalidTarget
    }

    public class GameUIManager : BaseGameManager
    {
        CursorType _cursorType;
        GlobalCursorData _globalCursorData;

        public override void Init()
        {
            base.Init();

            _cursorType = CursorType.Default;
            _globalCursorData = GlobalSOManager.GetGlobalSO<GlobalCursorData>();
        }

        public override void Process()
        {
            GamePlayerManager playerManager = GameManagerMap.GetManager<GamePlayerManager>();
            PlayerState playerState = playerManager.GetCurrentPlayerState();

            CursorType cursorType = CursorType.Default;

            if(playerState is PlayerTargetSelectionState)
            {
                cursorType = CursorType.SelectTarget;

                PlayerTargetSelectionState targetSelectionState = (PlayerTargetSelectionState)playerState;
                if(targetSelectionState.HasInvalidTarget())
                {
                    cursorType = CursorType.InvalidTarget;
                }
            }

            UpdateCursorType(cursorType);
        }

        void UpdateCursorType(CursorType cursorType)
        {
            if(cursorType != _cursorType)
            {
                CursorInfo cursorInfo = GetCursorDataForType(cursorType);
                Cursor.SetCursor(cursorInfo.CursorSprite, cursorInfo.CursorHotspot, CursorMode.ForceSoftware);
            }

            _cursorType = cursorType;
        }

        CursorInfo GetCursorDataForType(CursorType cursorType)
        {
            switch(cursorType)
            {
                case CursorType.Default:
                    return _globalCursorData.DefaultCursor;
                case CursorType.SelectTarget:
                    return _globalCursorData.SelectTargetCursor;
                case CursorType.InvalidTarget:
                    return _globalCursorData.InvalidTargetCursor;
                default:
                    return _globalCursorData.DefaultCursor;
            }
        }
    }
}
