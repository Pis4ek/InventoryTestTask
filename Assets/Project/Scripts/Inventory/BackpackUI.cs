using System.Collections.Generic;
using Project.Scripts.Configs;
using R3;
using UnityEngine;

namespace Project.Scripts.Inventory
{
    public class BackpackUI : MonoBehaviour
    {
        [SerializeField] private BackpackInventorySlotUI _defaultSlot;
        
        private List<BackpackInventorySlotUI> _slots;
        private Camera _cam;
        private RectTransform _rectTransform;
        private bool _isInitialized = false;
        
        public Subject<int> OnSelect = new();
        public Subject<int> OnDeselect = new();

        public void Initialize(InventoryConfig config, Camera camera)
        {
            if (_isInitialized == false)
            {
                _isInitialized = true;
                _slots = new(config.Slots.Count);
                _cam = camera;
                _rectTransform = GetComponent<RectTransform>();

                for (var i = 0; i < config.Slots.Count; i++)
                {
                    var slotConfig = config.Slots[i];
                    var slot = Object.Instantiate(_defaultSlot, transform);
                    slot.name = $"{slotConfig.ItemType.ToString()} slot";
                    slot.Initialize(i, slotConfig);
                    slot.Activate();

                    slot.OnSelect.Subscribe(OnSelect.OnNext).AddTo(this);
                    slot.OnDeselect.Subscribe(OnDeselect.OnNext).AddTo(this);

                    _slots.Add(slot);
                }
            }
        }
        
        public void UpdatePoints(List<Transform> worldSlotPoints)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                Transform worldPoint = worldSlotPoints[i];
                RectTransform uiSlot = _slots[i].transform as RectTransform;

                Vector3 screenPos = _cam.WorldToScreenPoint(worldPoint.position);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform, screenPos, 
                        _cam, out var localPos))
                {
                    uiSlot.anchoredPosition = localPos;
                    uiSlot.Activate();
                }
                else
                {
                    uiSlot.Disactivate();
                }
            }
        }

        /*private void OnSlotSelected(int slotIndex)
        {
            
        }
        
        
        private void OnSlotDeselected(int slotIndex)
        {
            
        }*/
    }
}