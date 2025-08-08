using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Base class for laboratory equipment that can be interacted with.
    /// </summary>
    public class LabEquipment : MonoBehaviour, IInteractable
    {
        [Header("Equipment Settings")]
        [SerializeField] protected string equipmentName;
        [SerializeField] protected string promptText = "Press E to use";
        [SerializeField] protected bool requiresItem = false;
        [SerializeField] protected string requiredItemId;
        [SerializeField] protected string requiredItemPrompt = "Requires {0} to use";
        
        [Header("Audio")]
        [SerializeField] protected AudioClip useSound;
        [SerializeField] protected AudioClip errorSound;
        
        [Header("Events")]
        [SerializeField] protected UnityEvent onUse;
        
        // Components
        protected AudioSource audioSource;
        
        protected virtual void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // 3D sound
        }
        
        public virtual void Interact()
        {
            // Check if item is required
            if (requiresItem)
            {
                if (Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId))
                {
                    UseEquipment();
                }
                else
                {
                    // Play error sound
                    if (errorSound != null)
                    {
                        audioSource.PlayOneShot(errorSound);
                    }
                    
                    // Show error message
                    Debug.Log($"Requires {requiredItemId} to use!");
                }
            }
            else
            {
                UseEquipment();
            }
        }
        
        public virtual string GetInteractionPrompt()
        {
            if (requiresItem && (Inventory.Instance == null || !Inventory.Instance.HasItem(requiredItemId)))
            {
                return string.Format(requiredItemPrompt, requiredItemId);
            }
            
            return promptText;
        }
        
        /// <summary>
        /// Uses the equipment.
        /// </summary>
        protected virtual void UseEquipment()
        {
            // Play use sound
            if (useSound != null)
            {
                audioSource.PlayOneShot(useSound);
            }
            
            // Trigger event
            onUse?.Invoke();
        }
    }
    
    /// <summary>
    /// Represents a computer terminal in the laboratory.
    /// </summary>
    public class ComputerTerminal : LabEquipment
    {
        [Header("Terminal Settings")]
        [SerializeField] private string[] screenMessages;
        [SerializeField] private float typingSpeed = 0.05f;
        [SerializeField] private Material screenMaterial;
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color inactiveColor = Color.black;
        
        // Current state
        private bool isActive = false;
        private int currentMessageIndex = 0;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Initialize screen
            if (screenMaterial != null)
            {
                screenMaterial.SetColor("_EmissionColor", inactiveColor);
            }
        }
        
        protected override void UseEquipment()
        {
            base.UseEquipment();
            
            // Toggle terminal
            isActive = !isActive;
            
            // Update screen
            if (screenMaterial != null)
            {
                screenMaterial.SetColor("_EmissionColor", isActive ? activeColor : inactiveColor);
            }
            
            // Display message
            if (isActive && screenMessages.Length > 0)
            {
                StartCoroutine(TypeMessage());
            }
        }
        
        /// <summary>
        /// Types out a message on the terminal.
        /// </summary>
        private System.Collections.IEnumerator TypeMessage()
        {
            string message = screenMessages[currentMessageIndex];
            
            // Type each character
            for (int i = 0; i < message.Length; i++)
            {
                // Update UI with partial message
                string partialMessage = message.Substring(0, i + 1);
                Debug.Log(partialMessage); // This would update UI in a real implementation
                
                // Wait for next character
                yield return new WaitForSeconds(typingSpeed);
            }
            
            // Move to next message
            currentMessageIndex = (currentMessageIndex + 1) % screenMessages.Length;
        }
    }
    
    /// <summary>
    /// Represents a laboratory machine that can process items.
    /// </summary>
    public class LabMachine : LabEquipment
    {
        [Header("Machine Settings")]
        [SerializeField] private string outputItemId;
        [SerializeField] private float processTime = 3f;
        [SerializeField] private ParticleSystem processEffect;
        
        // Current state
        private bool isProcessing = false;
        
        protected override void UseEquipment()
        {
            if (isProcessing)
                return;
            
            base.UseEquipment();
            
            // Start processing
            isProcessing = true;
            
            // Play effect
            if (processEffect != null)
            {
                processEffect.Play();
            }
            
            // Process item
            StartCoroutine(ProcessItem());
        }
        
        /// <summary>
        /// Processes an item over time.
        /// </summary>
        private System.Collections.IEnumerator ProcessItem()
        {
            // Wait for process to complete
            yield return new WaitForSeconds(processTime);
            
            // Stop effect
            if (processEffect != null)
            {
                processEffect.Stop();
            }
            
            // Consume required item if needed
            if (requiresItem && Inventory.Instance != null)
            {
                InventoryItem requiredItem = Inventory.Instance.GetItem(requiredItemId);
                if (requiredItem != null)
                {
                    Inventory.Instance.RemoveItem(requiredItem);
                }
            }
            
            // Create output item if specified
            if (!string.IsNullOrEmpty(outputItemId))
            {
                // In a real implementation, this would create and add the output item to the inventory
                Debug.Log($"Created {outputItemId}");
            }
            
            // Reset state
            isProcessing = false;
        }
        
        public override string GetInteractionPrompt()
        {
            if (isProcessing)
            {
                return "Processing...";
            }
            
            return base.GetInteractionPrompt();
        }
    }
}