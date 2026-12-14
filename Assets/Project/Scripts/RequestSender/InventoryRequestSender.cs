using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Project.Scripts.Inventory;
using UnityEngine;

namespace Project.Scripts.RequestSender
{
    /// <summary>
    /// Слушатель для инвентарей, который отправляет изменение на сервер
    /// </summary>
    public class InventoryRequestSender
    {
        private const string API_URL = "https://wadahub.manerai.com/api/inventory/status";
        private const string AUTH_TOKEN = "kPERnYcWAY46xaSy8CEzanosAgsWM84Nx7SKM4QBSqPq6c7StWfGxzhxPfDh8MaP";
        
        private readonly HttpClient _httpClient = new();
        private readonly BackpackInventory _backpackInventory;

        public InventoryRequestSender(BackpackInventory backpackInventory)
        {
            _backpackInventory = backpackInventory;

            //_backpackInventory.OnItemAdded += (itemId, slotId) => SendInventoryEvent(itemId, slotId, "added");
            //_backpackInventory.OnItemRemoved += (itemId, slotId) => SendInventoryEvent(itemId, slotId, "removed");
        }

        private async Task SendInventoryEvent(int itemEntityId, int slotId, string action)
        {
            if (itemEntityId < 0)
            {
                Debug.LogError("Invalid inventory event data.");
                return;
            }
        
            InventoryEvent inventoryEvent = new InventoryEvent { ItemId = itemEntityId, SlotId = slotId, Action = action };
            string jsonData = JsonUtility.ToJson(inventoryEvent);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
        
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {AUTH_TOKEN}");
        
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(API_URL, content);
                string responseText = await response.Content.ReadAsStringAsync();
            
                if (response.IsSuccessStatusCode)
                {
                    Debug.Log($"Server Response: {responseText}");
                }
                else
                {
                    Debug.LogError($"Error sending request: {response.StatusCode} - {responseText}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Request failed: {ex.Message}");
            }
        }
    }
}