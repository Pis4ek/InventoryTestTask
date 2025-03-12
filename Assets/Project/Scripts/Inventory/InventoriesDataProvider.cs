using System.Collections.Generic;
using Project.Scripts.Configs;

namespace Project.Scripts.Inventory
{
    public class InventoriesDataProvider
    {
        private readonly Dictionary<string, InventoryConfig> _configsMap;
        private readonly Dictionary<int, BackpackInventory> _entitiesMap;
        private int _newItemEntityID;
        
        public InventoriesDataProvider(InventoriesConfig config)
        {
            _configsMap = new(config.Inventories.Count);
            _entitiesMap = new();

            foreach (var inventoryConfig in config.Inventories)
            {
                _configsMap.Add(inventoryConfig.ID, inventoryConfig);
            }
        }

        /*public bool TryGetConfigById(string itemID, out InventoryConfig itemConfig)
        {
            return _configsMap.TryGetValue(itemID, out itemConfig);
        }
        
        public bool TryGetItemById(int itemEntityID, out BackpackInventory itemEntity)
        {
            return _entitiesMap.TryGetValue(itemEntityID, out itemEntity);
        }

        public bool TryCreateNewItemEntity(string itemID, out BackpackInventory itemEntity)
        {
            if (_configsMap.TryGetValue(itemID, out var config))
            {
                itemEntity = new BackpackInventory(_newItemEntityID++, config);
                _entitiesMap.Add(itemEntity.EntityID, itemEntity);
                return true;
            }

            itemEntity = null;
            return false;
        }*/
    }
}