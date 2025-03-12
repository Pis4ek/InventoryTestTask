using System;
using Project.Scripts.Enums;
using UnityEngine;

namespace Project.Scripts.Configs
{
    [Serializable]
    public class InventorySlotConfig
    {
        [field: SerializeField] public ItemType ItemType { get; private set; }
        [field: SerializeField] public Vector3 LocalPositionOnBackpack { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}