using UnityEngine;

namespace Citoiba
{
    /// <summary>
    /// Represents a collectible item in the game world.
    /// </summary>
    public class CollectibleItem : MonoBehaviour, IInteractable
    {
        [Header("Item Settings")]
        [SerializeField] private string itemId;
        [SerializeField] private string itemName;
        [SerializeField] private string itemDescription;
        [SerializeField] private Sprite itemIcon;
        [SerializeField] private bool isConsumable = false;
        [SerializeField] private GameObject itemModel;
        
        [Header("Interaction Settings")]
        [SerializeField] private string promptText = "Press E to pick up";
        [SerializeField] private AudioClip pickupSound;
        
        [Header("Visual Effects")]
        [SerializeField] private float rotationSpeed = 50f;
        [SerializeField] private float bobSpeed = 1f;
        [SerializeField] private float bobHeight = 0.2f;
        
        // Components
        private AudioSource audioSource;
        private Vector3 startPosition;
        
        private void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // 3D sound
            
            // Cache start position
            startPosition = transform.position;
        }
        
        private void Update()
        {
            // Rotate item
            if (itemModel != null)
            {
                itemModel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
            
            // Bob item up and down
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
        
        public void Interact()
        {
            // Create inventory item
            InventoryItem item = new InventoryItem
            {
                Id = itemId,
                Name = itemName,
                Description = itemDescription,
                Icon = itemIcon,
                IsConsumable = isConsumable
            };
            
            // Add to inventory
            if (Inventory.Instance != null && Inventory.Instance.AddItem(item))
            {
                // Play pickup sound
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }
                
                // Destroy this object
                Destroy(gameObject);
            }
        }
        
        public string GetInteractionPrompt()
        {
            return promptText;
        }
    }
}