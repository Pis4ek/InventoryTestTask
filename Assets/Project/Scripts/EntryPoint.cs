using System;
using Project.Scripts.Configs;
using Project.Scripts.Inventory;
using Project.Scripts.Items;
using Project.Scripts.RequestSender;
using UnityEngine;

namespace Project.Scripts
{
    
    /// <summary>
    /// Это класс - точка входа  на сцену. Если бы использовался Zenject, то вместо него был бы MonoInstaller Zenject.
    /// При выполнении задания хотел реализовать один подход, который был бы уместен к подобному жанру, однако, немного
    /// не успел. Про него могу подробнее рассказать на собеседовании
    /// </summary>
    public class EntryPoint : MonoBehaviour
    {
        [SerializeField] private InventoryConfig _inventoryConfig;
        [SerializeField] private ItemsConfig _itemsConfig;
        [SerializeField] private BackpackView _backpackView;
        [SerializeField] private InteractionService _interactionService;
        
        private void Start()
        {
            var mainCamera = Camera.main;
            
            var itemDataProvider = new ItemsDataProvider(_itemsConfig);
            var inventory = new BackpackInventory(_inventoryConfig, itemDataProvider);

            var eventSender = new InventoryRequestSender(inventory);
            
            var itemObjectFactory = new ItemObjectFactory(itemDataProvider);

            itemObjectFactory.CreateNewItemObject("pickaxe_common_01", out _, new(0f, 0.5f));
            itemObjectFactory.CreateNewItemObject("potion_heal_small_01", out _, new(0.65f, 0.5f));
            itemObjectFactory.CreateNewItemObject("sword_gold_01", out _, new(-0.65f, 0.5f));
            
            _backpackView.Initialize(_inventoryConfig, inventory, mainCamera);
            
            _interactionService.Initialize(mainCamera, itemDataProvider, inventory);
        }
    }
}