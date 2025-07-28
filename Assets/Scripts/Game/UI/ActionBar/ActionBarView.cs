using NUnit.Framework;
using PFGame.Data;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(GridLayoutGroup))]
    public class ActionBarView : CanvasView
    {
        public int NumBarSlots = 10;
        public ActionBarSlot SlotPrefab;

        List<AsyncOperationHandle<Sprite>> _loadedSprites = new List<AsyncOperationHandle<Sprite>>();

        List<ActionBarSlot> _slotList = new List<ActionBarSlot>();
        GridLayoutGroup _layoutGroup;

        protected override void Awake()
        {
            base.Awake();

            Unity.Assertions.Assert.IsNotNull(SlotPrefab);

            _layoutGroup = GetComponent<GridLayoutGroup>();

            _slotList.Capacity = NumBarSlots;
            for(int i = 0; i < NumBarSlots; ++i)
            {
                ActionBarSlot newSlot = Instantiate(SlotPrefab, transform);
                _slotList.Add(newSlot);
            }
        }

        public List<ActionBarSlot> GetBarSlots()
        {
            return _slotList;
        }

        public void UpdateActionBarWithActions(List<Guid> actionGuidList)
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

                Guid actionGuid = actionGuidList.Count > i ? actionGuidList[i] : Guid.Empty;
                GuidObjectManager<ActionData> actionManager = GuidManagerMap.ActionManager;
                if(actionManager.TryGetGuidObject(actionGuid, out ActionData actionData))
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
                }
                else
                {
                    barSlot.ActionImage.sprite = null;
                    barSlot.ActionImage.enabled = false;
                }

                barSlot.SetAction(actionGuid);
            }
        }
    }
}
