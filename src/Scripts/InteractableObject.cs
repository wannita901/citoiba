using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Base class for objects that can be interacted with by the player.
    /// </summary>
    public class InteractableObject : MonoBehaviour, IInteractable
    {
        [Header("Interaction Settings")]
        [SerializeField] private string promptText = "Press E to interact";
        [SerializeField] private UnityEvent onInteract;
        
        [Header("Highlight Settings")]
        [SerializeField] private bool highlightOnHover = true;
        [SerializeField] private Color highlightColor = new Color(1f, 0.8f, 0.2f, 1f);
        
        private Renderer[] renderers;
        private Material[] originalMaterials;
        private Material[] highlightMaterials;
        private bool isHighlighted = false;
        
        private void Awake()
        {
            // Cache renderers
            renderers = GetComponentsInChildren<Renderer>();
            
            // Cache original materials
            int totalMaterials = 0;
            foreach (Renderer renderer in renderers)
            {
                totalMaterials += renderer.materials.Length;
            }
            
            originalMaterials = new Material[totalMaterials];
            highlightMaterials = new Material[totalMaterials];
            
            int index = 0;
            foreach (Renderer renderer in renderers)
            {
                foreach (Material material in renderer.materials)
                {
                    originalMaterials[index] = material;
                    
                    // Create highlight material
                    highlightMaterials[index] = new Material(material);
                    highlightMaterials[index].color = highlightColor;
                    
                    index++;
                }
            }
        }
        
        public void Interact()
        {
            onInteract?.Invoke();
        }
        
        public string GetInteractionPrompt()
        {
            return promptText;
        }
        
        public void Highlight()
        {
            if (!highlightOnHover || isHighlighted)
                return;
            
            isHighlighted = true;
            
            int index = 0;
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = new Material[renderer.materials.Length];
                for (int i = 0; i < renderer.materials.Length; i++)
                {
                    materials[i] = highlightMaterials[index + i];
                }
                renderer.materials = materials;
                index += renderer.materials.Length;
            }
        }
        
        public void RemoveHighlight()
        {
            if (!isHighlighted)
                return;
            
            isHighlighted = false;
            
            int index = 0;
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = new Material[renderer.materials.Length];
                for (int i = 0; i < renderer.materials.Length; i++)
                {
                    materials[i] = originalMaterials[index + i];
                }
                renderer.materials = materials;
                index += renderer.materials.Length;
            }
        }
    }
}