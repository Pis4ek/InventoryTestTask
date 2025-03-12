using Project.Scripts.Enums;
using Project.Scripts.Items;
using UnityEngine;

namespace Project.Scripts.Configs
{
    [CreateAssetMenu(fileName = "ItemConfig", menuName = "Configs/Item Config")]
    public class ItemConfig : ScriptableObject
    {
        [field: SerializeField] public string ID { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public ItemType Type { get; private set; } = ItemType.Undefined;
        [field: SerializeField] public float Weight { get; private set; } = 1.0f;
        [field: SerializeField] public ItemView Prefab { get; private set; }
    }
}