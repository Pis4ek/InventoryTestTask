using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Configs
{
    [CreateAssetMenu(fileName = "ItemsConfig", menuName = "Configs/Items Config")]
    
    public class ItemsConfig : ScriptableObject
    {
        [SerializeField] private List<ItemConfig> _items;
        
        public IReadOnlyList<ItemConfig> Items => _items;
    }
}