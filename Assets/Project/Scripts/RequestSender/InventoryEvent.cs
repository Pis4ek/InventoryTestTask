using System;

namespace Project.Scripts.RequestSender
{
    /// <summary>
    ///  Заглушка для тестовой отправки данных на сервер
    /// </summary>
    [Serializable]
    public struct InventoryEvent
    {
        public int ItemId;
        public int SlotId;
        public string Action; // "added" или "removed"
    }
}