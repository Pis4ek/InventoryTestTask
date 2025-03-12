using System.Collections.Generic;
using Project.Scripts.Configs;
using Unity.VisualScripting.Dependencies.NCalc;

namespace Project.Scripts.Items
{
    /// <summary>
    /// Этот класс дает доступ к сущностям и их визуальному представлению в мире, если такое существует
    /// </summary>
    public class ItemsDataProvider
    {
        private readonly Dictionary<string, ItemConfig> _configsMap;
        private readonly Dictionary<int, ItemEntity> _entitiesMap;
        private readonly Dictionary<int, ItemView> _viewsMap;
        private int _newItemEntityID;
        
        public ItemsDataProvider(ItemsConfig config)
        {
            _configsMap = new(config.Items.Count);
            _entitiesMap = new();
            _viewsMap = new();

            foreach (var itemConfig in config.Items)
            {
                _configsMap.Add(itemConfig.ID, itemConfig);
            }
        }

        public bool TryGetConfigById(string itemID, out ItemConfig itemConfig)
        {
            return _configsMap.TryGetValue(itemID, out itemConfig);
        }
        
        public bool TryGetItemById(int itemEntityID, out ItemEntity itemEntity)
        {
            return _entitiesMap.TryGetValue(itemEntityID, out itemEntity);
        }

        public bool TryCreateNewItemEntity(string itemID, out ItemEntity itemEntity)
        {
            if (_configsMap.TryGetValue(itemID, out var config))
            {
                itemEntity = new ItemEntity(_newItemEntityID++, config);
                _entitiesMap.Add(itemEntity.EntityID, itemEntity);
                return true;
            }

            itemEntity = null;
            return false;
        }
        
        public bool TryGetViewForEntity(int itemEntityID, out ItemView itemView)
        {
            return _viewsMap.TryGetValue(itemEntityID, out itemView);
        }
        
        public bool TryRegisterViewForEntity(int itemEntityID, ItemView itemView)
        {
            // для более правильной валидации регистрации нужно немного переделать систему, что я не успел сделать :)
            if(_viewsMap.ContainsKey(itemEntityID)) return false;
            
            _viewsMap.Add(itemEntityID, itemView);
            return true;
        }
    }
}