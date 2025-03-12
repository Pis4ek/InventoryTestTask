using Project.Scripts.Enums;

namespace Project.Scripts.Inventory
{
    public interface IInventorySlot
    {
        public int SlotIndex { get; }
        public ItemType ItemType { get; }
        public int ItemEntityID { get; }
        public bool HasItem { get; }
    }
}