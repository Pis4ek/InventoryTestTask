using UnityEngine;

namespace Project.Scripts.Items
{
    public class ItemObjectFactory
    {
        private readonly ItemsDataProvider _dataProvider;

        public ItemObjectFactory(ItemsDataProvider dataProvider)
        {
            _dataProvider = dataProvider;
        }
        
        public bool CreateNewItemObject(string itemID, out ItemView itemView, Vector3 position = new())
        {
            if (_dataProvider.TryCreateNewItemEntity(itemID, out var entity))
            {
                return CreateObjectForItemEntity(entity, out itemView, position);
            }

            itemView = null;
            return false;
        }
        
        
        public bool CreateObjectForItemEntity(int entityID, out ItemView itemView, Vector3 position = new())
        {
            if (_dataProvider.TryGetItemById(entityID, out var entity))
            {
                return CreateObjectForItemEntity(entity, out itemView, position);
            }
            itemView = null;
            return false;
        }
        
        public bool CreateObjectForItemEntity(ItemEntity entity, out ItemView itemView, Vector3 position = new())
        {
            if (_dataProvider.TryGetConfigById(entity.ItemID, out var config))
            {
                itemView = Object.Instantiate(config.Prefab);
                itemView.name = $"{entity.ItemID} {entity.EntityID}";
                itemView.transform.position = position;
                itemView.Initialize(entity.EntityID, entity.ItemID);
                
                _dataProvider.TryRegisterViewForEntity(entity.EntityID, itemView);
                
                return true;
            }
            itemView = null;
            return false;
        }
    }
}