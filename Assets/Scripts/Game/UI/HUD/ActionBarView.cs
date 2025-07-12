using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PFGame.UI.View
{
    [RequireComponent(typeof(GridLayoutGroup))]
    public class ActionBarView : CanvasView
    {
        public int NumBarSlots = 10;
        public Sprite SlotOutlineImage;

        List<ActionBarSlot> _slotList = new List<ActionBarSlot>();
        GridLayoutGroup _layoutGroup;

        private void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(SlotOutlineImage);

            _layoutGroup = GetComponent<GridLayoutGroup>();

            _slotList.Capacity = NumBarSlots;
            for(int i = 0; i < NumBarSlots; ++i)
            {
                GameObject barSlotObject = new GameObject(string.Format("ActionSlot{0}", i));
                barSlotObject.transform.SetParent(transform);

                Image slotOutline = barSlotObject.AddComponent<Image>();
                slotOutline.sprite = SlotOutlineImage;

                ActionBarSlot slotComp = barSlotObject.AddComponent<ActionBarSlot>();
                _slotList.Add(slotComp);
            }
        }
    }
}
