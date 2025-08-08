using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Manages the player's inventory.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [Header("Inventory Settings")]
        [SerializeField] private int maxSlots = 10;
        [SerializeField] private List<InventoryItem> items = new List<InventoryItem>();
        
        [Header("Events")]
        [SerializeField] private UnityEvent<InventoryItem> onItemAdded;
        [SerializeField] private UnityEvent<InventoryItem> onItemRemoved;
        [SerializeField] private UnityEvent<InventoryItem> onItemUsed;
        
        // Singleton instance
        public static Inventory Instance { get; private set; }
        
        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
        }
        
        /// <summary>
        /// Adds an item to the inventory.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <returns>True if the item was added successfully, false otherwise.</returns>
        public bool AddItem(InventoryItem item)
        {
            // Check if inventory is full
            if (items.Count >= maxSlots)
            {
                Debug.Log("Inventory is full!");
                return false;
            }
            
            // Add item
            items.Add(item);
            
            // Trigger event
            onItemAdded?.Invoke(item);
            
            // Update UI
            UpdateUI();
            
            return true;
        }
        
        /// <summary>
        /// Removes an item from the inventory.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        /// <returns>True if the item was removed successfully, false otherwise.</returns>
        public bool RemoveItem(InventoryItem item)
        {
            // Check if item exists in inventory
            if (!items.Contains(item))
            {
                Debug.Log("Item not found in inventory!");
                return false;
            }
            
            // Remove item
            items.Remove(item);
            
            // Trigger event
            onItemRemoved?.Invoke(item);
            
            // Update UI
            UpdateUI();
            
            return true;
        }
        
        /// <summary>
        /// Uses an item from the inventory.
        /// </summary>
        /// <param name="item">The item to use.</param>
        /// <returns>True if the item was used successfully, false otherwise.</returns>
        public bool UseItem(InventoryItem item)
        {
            // Check if item exists in inventory
            if (!items.Contains(item))
            {
                Debug.Log("Item not found in inventory!");
                return false;
            }
            
            // Use item
            item.Use();
            
            // Trigger event
            onItemUsed?.Invoke(item);
            
            // Remove item if consumable
            if (item.IsConsumable)
            {
                RemoveItem(item);
            }
            
            // Update UI
            UpdateUI();
            
            return true;
        }
        
        /// <summary>
        /// Gets all items in the inventory.
        /// </summary>
        /// <returns>A list of inventory items.</returns>
        public List<InventoryItem> GetItems()
        {
            return new List<InventoryItem>(items);
        }
        
        /// <summary>
        /// Checks if the inventory contains an item with the specified ID.
        /// </summary>
        /// <param name="itemId">The ID of the item to check for.</param>
        /// <returns>True if the inventory contains the item, false otherwise.</returns>
        public bool HasItem(string itemId)
        {
            return items.Exists(item => item.Id == itemId);
        }
        
        /// <summary>
        /// Gets an item from the inventory by its ID.
        /// </summary>
        /// <param name="itemId">The ID of the item to get.</param>
        /// <returns>The item if found, null otherwise.</returns>
        public InventoryItem GetItem(string itemId)
        {
            return items.Find(item => item.Id == itemId);
        }
        
        /// <summary>
        /// Updates the inventory UI.
        /// </summary>
        private void UpdateUI()
        {
            // Update UI if needed
            // This would be implemented in a UI manager
        }
    }
    
    /// <summary>
    /// Represents an item in the inventory.
    /// </summary>
    [System.Serializable]
    public class InventoryItem
    {
        public string Id;
        public string Name;
        public string Description;
        public Sprite Icon;
        public bool IsConsumable;
        public UnityEvent OnUse;
        
        /// <summary>
        /// Uses the item.
        /// </summary>
        public void Use()
        {
            OnUse?.Invoke();
        }
    }
}