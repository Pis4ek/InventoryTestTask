using Project.Scripts.Enums;

namespace Project.Scripts.Inventory
{
    public class InventorySlot : IInventorySlot
    {
        public int SlotIndex { get; private set; }
        public ItemType ItemType { get; private set; }
        public int ItemEntityID { get; set; } = -1;
        public bool HasItem => ItemEntityID > -1;
        
        public InventorySlot(int slotIndex, ItemType itemType)
        {
            SlotIndex = slotIndex;
            ItemType = itemType;
        }
    }
}