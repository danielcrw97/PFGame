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
        public ActionBarSlot SlotPrefab;

        List<ActionBarSlot> _slotList = new List<ActionBarSlot>();
        GridLayoutGroup _layoutGroup;

        private void Awake()
        {
            Unity.Assertions.Assert.IsNotNull(SlotPrefab);

            _layoutGroup = GetComponent<GridLayoutGroup>();

            _slotList.Capacity = NumBarSlots;
            for(int i = 0; i < NumBarSlots; ++i)
            {
                ActionBarSlot newSlot = Instantiate(SlotPrefab, transform);
                _slotList.Add(newSlot);
            }
        }
    }
}
