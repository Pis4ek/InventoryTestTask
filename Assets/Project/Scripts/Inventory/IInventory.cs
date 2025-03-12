using System;
using System.Collections.Generic;

namespace Project.Scripts.Inventory
{
    public interface IInventory
    {
        public IReadOnlyList<IInventorySlot> Slots { get; }
        public event Action<int, int> OnItemAdded;
        public event Action<int, int> OnItemRemoved;
        
        public bool TryAddItem(int itemEntityID);

        public bool TryRemoveItem(int itemEntityID);
    }
}