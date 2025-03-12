using System.Collections.Generic;
using Project.Scripts.Configs;
using Project.Scripts.Enums;
using UnityEngine;
using R3;

namespace Project.Scripts.Inventory
{
    /// <summary>
    /// Визуальное представление рюкзака. Впринципе тут было не обязательно иметь внутри UI и Canvas. Это можно было
    /// реализовать и через Canvas камеры
    /// </summary>
    public class BackpackView : MonoBehaviour
    {
        [SerializeField] private BackpackUI _ui;
        
        private InventoryConfig _config;
        private BackpackInventory _inventory;
        private Camera _cam;
        private List<Transform> _slotPoints;
        private int _selectedSlot = -1;
        private bool _isInitialized = false;
        private bool _isInventoryShown = false;

        public void Initialize(InventoryConfig config, BackpackInventory inventory, Camera camera)
        {
            if (_isInitialized == false)
            {
                // данный код нужно бы вынести в отдельный класс-фабрику по примеру предметов
                
                _isInitialized = true;
                _slotPoints = new(config.Slots.Count);
                _cam = camera;
                _config = config;
                _inventory = inventory;

                foreach (var slotConfig in config.Slots)
                {
                    var pointName = $"{slotConfig.ItemType.ToString()} slot point";
                    var point = new GameObject(pointName).transform;
                    point.SetParent(transform);
                    point.localPosition = slotConfig.LocalPositionOnBackpack;
                    
                    _slotPoints.Add(point);
                }
                
                _ui.Initialize(config, _cam);
                
                _ui.OnSelect.Subscribe(OnSlotSelected).AddTo(this);
                _ui.OnDeselect.Subscribe(OnSlotDeselected).AddTo(this);
            }
        }
        
        public void ShowInventory()
        {
            if (_isInitialized == false) return;
            if (_isInventoryShown == false)
            {
                _ui.Activate();
                _ui.UpdatePoints(_slotPoints);
                // если бы у нас было предвижение игрока и камеры то UpdatePoints нужно было бы вызывать каждый кадр
            }

            _isInventoryShown = true;
        }
        
        public void HideInventory()
        {
            _ui.Disactivate();

            _isInventoryShown = false;
        }

        public bool TryGetSelectedSlot(out IInventorySlot slot, out Transform slotPoint)
        {
            if (_selectedSlot != -1)
            {
                slot = _inventory.Slots[_selectedSlot];
                slotPoint = _slotPoints[_selectedSlot];
                return true;
            }
            slot = null;
            slotPoint = null;
            return false;
        }
        
        private void OnSlotSelected(int slotIndex)
        {
            _selectedSlot = slotIndex;
        }
        
        private void OnSlotDeselected(int slotIndex)
        {
            _selectedSlot = -1;
        }
    }
}