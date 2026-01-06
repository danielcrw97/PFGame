using PFGame.Combat;
using PFGame.Data;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    public class ActionBarView : CanvasView
    {
        public int NumBarSlots = 10;
        public GridLayoutGroup GridLayout;

        [AssetsOnly]
        public ActionBarSlot SlotPrefab;

        List<AsyncOperationHandle<Sprite>> _loadedSprites = new List<AsyncOperationHandle<Sprite>>();

        List<ActionBarSlot> _slotList = new List<ActionBarSlot>();

        protected override void Awake()
        {
            base.Awake();

            Unity.Assertions.Assert.IsNotNull(GridLayout);
            Unity.Assertions.Assert.IsNotNull(SlotPrefab);

            _slotList.Capacity = NumBarSlots;
            for(int i = 0; i < NumBarSlots; ++i)
            {
                ActionBarSlot newSlot = Instantiate(SlotPrefab, GridLayout.transform);
                _slotList.Add(newSlot);
            }
        }

        public List<ActionBarSlot> GetBarSlots()
        {
            return _slotList;
        }

        // TODO dcrowe this uses gameplay code, stick this in ActionBarController
        public void UpdateActionBarWithActions(Character.PFHero hero, List<CharacterAction> actionList)
        {
            // Release sprites
            foreach(var spriteHandle in _loadedSprites)
            {
                spriteHandle.Release();
            }
            _loadedSprites.Clear();

            for (int i = 0; i < _slotList.Count; ++i)
            {
                ActionBarSlot barSlot = _slotList[i];

                CharacterAction action = actionList.Count > i ? actionList[i] : new CharacterAction(Guid.Empty);
                Guid actionGuid = actionList.Count > i ? action.ActionGuid : Guid.Empty;

                if (actionGuid == Guid.Empty)
                {
                    barSlot.SetAction(action, false);
                    continue;
                }

                bool canUseAction = false;
                ref readonly ActionData actionData = ref GuidManagerMap.ActionManager.TryGetGuidObject(actionGuid, out bool success);
                if (success)
                {
                    // TODO make async?
                    if(actionData.ActionImage.IsValid())
                    {
                        barSlot.ActionImage.sprite = (Sprite)actionData.ActionImage.Asset;
                        barSlot.ActionImage.enabled = true;
                    }
                    else
                    {
                        AsyncOperationHandle<Sprite> spriteLoadOp = actionData.ActionImage.LoadAssetAsync();
                        Sprite loadedSprite = spriteLoadOp.WaitForCompletion();

                        barSlot.ActionImage.sprite = loadedSprite;
                        barSlot.ActionImage.enabled = true;

                        _loadedSprites.Add(spriteLoadOp);
                    }

                    canUseAction = ActionHelpers.CanCharacterUseAction(hero, action, actionData);
                }
                else
                {
                    barSlot.ActionImage.sprite = null;
                    barSlot.ActionImage.enabled = false;
                }

                barSlot.SetAction(action, canUseAction);
            }
        }
    }
}
