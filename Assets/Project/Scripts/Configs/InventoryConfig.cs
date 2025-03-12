using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Configs
{
    [CreateAssetMenu(fileName = "BackpackConfig", menuName = "Configs/Backpack Config")]
    public class InventoryConfig : ScriptableObject
    {
        [SerializeField] private List<InventorySlotConfig> _slots;
        
        
        [field: SerializeField] public string ID { get; private set; }
        public IReadOnlyList<InventorySlotConfig> Slots => _slots;
    }
}