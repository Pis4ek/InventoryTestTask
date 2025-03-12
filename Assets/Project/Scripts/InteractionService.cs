using System;
using Project.Scripts.Inventory;
using Project.Scripts.Items;
using UnityEngine;

namespace Project.Scripts
{
    /// <summary>
    /// Этот класс отвечает за обработку взаимодействия между объектами. Если бы у нас было много действий нужно было бы
    /// вынести каждое действие  в отдельный класс. Также еще нужно было бы отделить ввод с клавиатуры в отдельный класс
    /// </summary>
    public class InteractionService : MonoBehaviour
    {
        [SerializeField] private LayerMask _interactableObjectLayerMask;

        private ItemsDataProvider _itemsDataProvider;
        private Camera _cam;
        private BackpackView _backpackView;
        private IItemView _itemView;
        private BackpackInventory _backpackInventory;

        public void Initialize(Camera camera, ItemsDataProvider itemsDataProvider, BackpackInventory backpackInventory)
        {
            _cam = camera;
            _itemsDataProvider = itemsDataProvider;
            _backpackInventory = backpackInventory;
        }

        private void Update()
        {
            if(_itemsDataProvider == null || _cam == null) return;
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                OnKeyDown();
            }
            else if (Input.GetKey(KeyCode.Mouse0))
            {
                OnKeyStayPressed();
            }
            else if (Input.GetKeyUp(KeyCode.Mouse0))
            {
                OnKeyUp();
            }
        }

        /// <summary>
        /// В этом методе обрабатываем в какой точке началось зажатие ЛКМ и был ли предмет в этой точке
        /// </summary>
        private void OnKeyDown()
        {
            var ray = _cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 15f, _interactableObjectLayerMask))
            {
                if (hit.transform.CompareTag("PickableObject"))
                {
                    if (hit.transform.TryGetComponent(out IItemView item))
                    {
                        _itemView = item;
                    }
                }
            }
        }

        /// <summary>
        /// Проверяем не был ли рюкзак в этом кадре под мышью.
        /// </summary>
        private void OnKeyStayPressed()
        {
            var ray = _cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 15f, _interactableObjectLayerMask))
            {
                if (hit.transform.CompareTag("Backpack"))
                {
                    if (_backpackView != null) return;
                    if (hit.transform.TryGetComponent(out BackpackView view))
                    {
                        SelectBackpack(view);
                    }
                }
            }
        }

        /// <summary>
        /// Обрабатывает отпускание ЛКМ. Проверяем собрали ли мы при зажатии предмет и рюкзак, и выполняем
        /// соответствующие действие
        /// </summary>
        private void OnKeyUp()
        {
            if (_backpackView != null)
            {
                if (_itemView != null)
                {
                    var hasSelectedSlot = _backpackView.TryGetSelectedSlot(out var slot, out var point);
                    var hasItemEntity = _itemsDataProvider.TryGetItemById(_itemView.EntityID, out var item);
                    
                    if (hasSelectedSlot && hasItemEntity && slot.ItemType == item.Type)
                    {
                        _itemView.AttachToPoint(point);
                        _backpackInventory.TryAddItem(item.EntityID);
                    }
                }
                else
                {
                    if (_backpackView.TryGetSelectedSlot(out var slot, out _))
                    {

                        if (_itemsDataProvider.TryGetViewForEntity(slot.ItemEntityID, out var view))
                        {
                            view.Detach();
                            _backpackInventory.TryRemoveItem(slot.ItemEntityID);
                        }
                    }
                }

                DeselectBackpack();
            }

            _itemView = null;
        }

        private void SelectBackpack(BackpackView view)
        {
            _backpackView = view;
            view.ShowInventory();
        }
        
        private void DeselectBackpack()
        {
            _backpackView.HideInventory();
            _backpackView = null;
        }
    }
}