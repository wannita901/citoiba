using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Citoiba
{
    /// <summary>
    /// Manages the main menu UI and functionality.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [Header("Menu Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject creditsPanel;
        
        [Header("Buttons")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button backButton;
        
        [Header("Options")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Toggle fullscreenToggle;
        
        [Header("Audio")]
        [SerializeField] private AudioClip buttonSound;
        [SerializeField] private AudioClip backgroundMusic;
        
        // Components
        private AudioSource audioSource;
        
        private void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.spatialBlend = 0f; // 2D sound
            
            // Initialize UI
            ShowMainPanel();
            
            // Add button listeners
            if (startButton != null)
                startButton.onClick.AddListener(OnStartButtonClicked);
            
            if (optionsButton != null)
                optionsButton.onClick.AddListener(OnOptionsButtonClicked);
            
            if (creditsButton != null)
                creditsButton.onClick.AddListener(OnCreditsButtonClicked);
            
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitButtonClicked);
            
            if (backButton != null)
                backButton.onClick.AddListener(OnBackButtonClicked);
            
            // Add options listeners
            if (volumeSlider != null)
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            
            if (sensitivitySlider != null)
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            
            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
        }
        
        private void Start()
        {
            // Show cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            // Play background music
            if (backgroundMusic != null)
            {
                audioSource.clip = backgroundMusic;
                audioSource.Play();
            }
            
            // Load saved options
            LoadOptions();
        }
        
        /// <summary>
        /// Shows the main menu panel.
        /// </summary>
        private void ShowMainPanel()
        {
            if (mainPanel != null)
                mainPanel.SetActive(true);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(false);
            
            if (creditsPanel != null)
                creditsPanel.SetActive(false);
        }
        
        /// <summary>
        /// Shows the options panel.
        /// </summary>
        private void ShowOptionsPanel()
        {
            if (mainPanel != null)
                mainPanel.SetActive(false);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(true);
            
            if (creditsPanel != null)
                creditsPanel.SetActive(false);
        }
        
        /// <summary>
        /// Shows the credits panel.
        /// </summary>
        private void ShowCreditsPanel()
        {
            if (mainPanel != null)
                mainPanel.SetActive(false);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(false);
            
            if (creditsPanel != null)
                creditsPanel.SetActive(true);
        }
        
        /// <summary>
        /// Plays a button sound.
        /// </summary>
        private void PlayButtonSound()
        {
            if (buttonSound != null)
            {
                audioSource.PlayOneShot(buttonSound);
            }
        }
        
        /// <summary>
        /// Loads saved options.
        /// </summary>
        private void LoadOptions()
        {
            // Load volume
            float volume = PlayerPrefs.GetFloat("Volume", 0.75f);
            if (volumeSlider != null)
                volumeSlider.value = volume;
            
            // Load sensitivity
            float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 2.0f);
            if (sensitivitySlider != null)
                sensitivitySlider.value = sensitivity;
            
            // Load fullscreen
            bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            if (fullscreenToggle != null)
                fullscreenToggle.isOn = fullscreen;
        }
        
        /// <summary>
        /// Saves options.
        /// </summary>
        private void SaveOptions()
        {
            // Save volume
            if (volumeSlider != null)
                PlayerPrefs.SetFloat("Volume", volumeSlider.value);
            
            // Save sensitivity
            if (sensitivitySlider != null)
                PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
            
            // Save fullscreen
            if (fullscreenToggle != null)
                PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
            
            PlayerPrefs.Save();
        }
        
        #region Button Handlers
        
        /// <summary>
        /// Handles the start button click.
        /// </summary>
        private void OnStartButtonClicked()
        {
            PlayButtonSound();
            
            // Start game
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartNewGame();
            }
        }
        
        /// <summary>
        /// Handles the options button click.
        /// </summary>
        private void OnOptionsButtonClicked()
        {
            PlayButtonSound();
            ShowOptionsPanel();
        }
        
        /// <summary>
        /// Handles the credits button click.
        /// </summary>
        private void OnCreditsButtonClicked()
        {
            PlayButtonSound();
            ShowCreditsPanel();
        }
        
        /// <summary>
        /// Handles the quit button click.
        /// </summary>
        private void OnQuitButtonClicked()
        {
            PlayButtonSound();
            
            // Quit game
            if (GameManager.Instance != null)
            {
                GameManager.Instance.QuitGame();
            }
        }
        
        /// <summary>
        /// Handles the back button click.
        /// </summary>
        private void OnBackButtonClicked()
        {
            PlayButtonSound();
            SaveOptions();
            ShowMainPanel();
        }
        
        #endregion
        
        #region Options Handlers
        
        /// <summary>
        /// Handles volume slider changes.
        /// </summary>
        /// <param name="value">The new volume value.</param>
        private void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
        }
        
        /// <summary>
        /// Handles sensitivity slider changes.
        /// </summary>
        /// <param name="value">The new sensitivity value.</param>
        private void OnSensitivityChanged(float value)
        {
            // This will be used by the player controller
        }
        
        /// <summary>
        /// Handles fullscreen toggle changes.
        /// </summary>
        /// <param name="isFullscreen">Whether fullscreen is enabled.</param>
        private void OnFullscreenToggled(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
        }
        
        #endregion
    }
}