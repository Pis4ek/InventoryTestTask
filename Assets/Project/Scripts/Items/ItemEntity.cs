using Project.Scripts.Configs;
using Project.Scripts.Enums;

namespace Project.Scripts.Items
{
    public class ItemEntity
    {
        private ItemConfig _config;

        public int EntityID { get; private set; }
        public string ItemID => _config.ID;
        public string Name => _config.Name;
        public ItemType Type => _config.Type;
        public float Weight => _config.Weight;
        
        public ItemEntity(int entityID, ItemConfig config)
        {
            _config = config;
            EntityID = entityID;
        }
    }
}