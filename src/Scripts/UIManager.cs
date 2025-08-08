using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Citoiba
{
    /// <summary>
    /// Manages all UI elements in the game.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject interactionPromptPanel;
        [SerializeField] private TextMeshProUGUI interactionPromptText;
        [SerializeField] private GameObject crosshair;
        
        [Header("HUD Elements")]
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI objectiveText;
        
        // Singleton instance
        public static UIManager Instance { get; private set; }
        
        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Initialize UI
            HideInteractionPrompt();
        }
        
        /// <summary>
        /// Shows the interaction prompt with the specified text.
        /// </summary>
        /// <param name="promptText">The text to display.</param>
        public void ShowInteractionPrompt(string promptText)
        {
            if (interactionPromptPanel != null && interactionPromptText != null)
            {
                interactionPromptPanel.SetActive(true);
                interactionPromptText.text = promptText;
            }
        }
        
        /// <summary>
        /// Hides the interaction prompt.
        /// </summary>
        public void HideInteractionPrompt()
        {
            if (interactionPromptPanel != null)
            {
                interactionPromptPanel.SetActive(false);
            }
        }
        
        /// <summary>
        /// Updates the health bar value.
        /// </summary>
        /// <param name="currentHealth">Current health value.</param>
        /// <param name="maxHealth">Maximum health value.</param>
        public void UpdateHealthBar(float currentHealth, float maxHealth)
        {
            if (healthBar != null)
            {
                healthBar.value = currentHealth / maxHealth;
            }
        }
        
        /// <summary>
        /// Sets the objective text.
        /// </summary>
        /// <param name="text">The objective text to display.</param>
        public void SetObjectiveText(string text)
        {
            if (objectiveText != null)
            {
                objectiveText.text = text;
            }
        }
        
        /// <summary>
        /// Shows or hides the crosshair.
        /// </summary>
        /// <param name="show">Whether to show the crosshair.</param>
        public void ShowCrosshair(bool show)
        {
            if (crosshair != null)
            {
                crosshair.SetActive(show);
            }
        }
        
        /// <summary>
        /// Shows or hides the HUD.
        /// </summary>
        /// <param name="show">Whether to show the HUD.</param>
        public void ShowHUD(bool show)
        {
            if (hudPanel != null)
            {
                hudPanel.SetActive(show);
            }
        }
    }
}