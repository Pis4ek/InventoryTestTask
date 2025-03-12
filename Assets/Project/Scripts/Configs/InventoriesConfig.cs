using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Project.Scripts.Configs
{
    [CreateAssetMenu(fileName = "InventoriesConfig", menuName = "Configs/Inventories Config")]
    public class InventoriesConfig : ScriptableObject
    {
        [SerializeField] private List<InventoryConfig> _inventories;
        
        public IReadOnlyList<InventoryConfig> Inventories => _inventories;
    }
}