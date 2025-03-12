using Project.Scripts.Configs;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Scripts.Inventory
{
    public class BackpackInventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image _background;
        [SerializeField] private Image _slotTypeIcon;

        private int _slotIndex;

        public Subject<int> OnSelect = new();
        public Subject<int> OnDeselect = new();

        public void Initialize(int slotIndex, InventorySlotConfig config)
        {
            _slotIndex = slotIndex;
            _slotTypeIcon.sprite = config.Icon;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnSelect.OnNext(_slotIndex);
        }


        public void OnPointerExit(PointerEventData eventData)
        {
            OnDeselect.OnNext(_slotIndex);
        }
    }
}