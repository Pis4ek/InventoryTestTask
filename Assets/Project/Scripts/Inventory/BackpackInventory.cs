using System;
using System.Collections.Generic;
using Project.Scripts.Configs;
using Project.Scripts.Items;
namespace Project.Scripts.Inventory
{
    public class BackpackInventory : IInventory
    {
        private ItemsDataProvider _itemDataProvider;
        private List<InventorySlot> _slots;
        
        public IReadOnlyList<IInventorySlot> Slots => _slots;
        public event Action<int, int> OnItemAdded;
        public event Action<int, int> OnItemRemoved;
        
        public BackpackInventory(InventoryConfig inventoryConfig, ItemsDataProvider itemDataProvider)
        {
            _itemDataProvider = itemDataProvider;
            _slots = new List<InventorySlot>(inventoryConfig.Slots.Count);

            for (var i = 0; i < inventoryConfig.Slots.Count; i++)
            {
                var slotConfig = inventoryConfig.Slots[i];
                _slots.Add(new(i, slotConfig.ItemType));
            }
        }

        public bool TryAddItem(int itemEntityID)
        {
            if (_itemDataProvider.TryGetItemById(itemEntityID, out var item))
            {
                foreach (var slot in _slots)
                {
                    if (item.Type == slot.ItemType && slot.HasItem == false)
                    {
                        slot.ItemEntityID = itemEntityID;
                        OnItemAdded?.Invoke(itemEntityID, slot.SlotIndex);
                        return true;
                    }
                }
            }
            return false;
        }
        
        public bool TryRemoveItem(int itemEntityID)
        {
            if (_itemDataProvider.TryGetItemById(itemEntityID, out var item))
            {
                foreach (var slot in _slots)
                {
                    if (itemEntityID == slot.ItemEntityID)
                    {
                        slot.ItemEntityID = -1;
                        OnItemRemoved?.Invoke(itemEntityID, slot.SlotIndex);
                        return true;
                    }
                }
            }
            return false;
        }
    }
}