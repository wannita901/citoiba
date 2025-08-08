using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Citoiba
{
    /// <summary>
    /// Manages the pause menu UI and functionality.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Header("Menu Panels")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject optionsPanel;
        
        [Header("Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button backButton;
        
        [Header("Options")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Toggle fullscreenToggle;
        
        [Header("Audio")]
        [SerializeField] private AudioClip buttonSound;
        
        // Components
        private AudioSource audioSource;
        
        private void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f; // 2D sound
            
            // Initialize UI
            if (pausePanel != null)
                pausePanel.SetActive(false);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(false);
            
            // Add button listeners
            if (resumeButton != null)
                resumeButton.onClick.AddListener(OnResumeButtonClicked);
            
            if (optionsButton != null)
                optionsButton.onClick.AddListener(OnOptionsButtonClicked);
            
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
            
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
            // Load saved options
            LoadOptions();
        }
        
        private void Update()
        {
            // Check for pause input
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
        
        /// <summary>
        /// Toggles the pause state.
        /// </summary>
        public void TogglePause()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TogglePause();
                
                // Show/hide pause menu
                bool isPaused = Time.timeScale == 0f;
                ShowPauseMenu(isPaused);
            }
        }
        
        /// <summary>
        /// Shows or hides the pause menu.
        /// </summary>
        /// <param name="show">Whether to show the pause menu.</param>
        public void ShowPauseMenu(bool show)
        {
            if (pausePanel != null)
                pausePanel.SetActive(show);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(false);
            
            // Show/hide cursor
            Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = show;
        }
        
        /// <summary>
        /// Shows the options panel.
        /// </summary>
        private void ShowOptionsPanel()
        {
            if (pausePanel != null)
                pausePanel.SetActive(false);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(true);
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
        /// Handles the resume button click.
        /// </summary>
        private void OnResumeButtonClicked()
        {
            PlayButtonSound();
            TogglePause();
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
        /// Handles the main menu button click.
        /// </summary>
        private void OnMainMenuButtonClicked()
        {
            PlayButtonSound();
            
            // Return to main menu
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMainMenu();
            }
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
            
            if (pausePanel != null)
                pausePanel.SetActive(true);
            
            if (optionsPanel != null)
                optionsPanel.SetActive(false);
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