using UnityEngine;

namespace Citoiba
{
    /// <summary>
    /// Interface for all objects that can be interacted with by the player.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Called when the player interacts with this object.
        /// </summary>
        void Interact();
        
        /// <summary>
        /// Gets the interaction prompt text to display to the player.
        /// </summary>
        /// <returns>The prompt text.</returns>
        string GetInteractionPrompt();
    }
}