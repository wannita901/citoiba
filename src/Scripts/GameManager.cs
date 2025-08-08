using UnityEngine;
using UnityEngine.SceneManagement;

namespace Citoiba
{
    /// <summary>
    /// Manages the overall game state and logic.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Game Settings")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameScene = "Laboratory";
        
        // Game state
        private bool isPaused = false;
        private bool isGameOver = false;
        
        // Singleton instance
        public static GameManager Instance { get; private set; }
        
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
        }
        
        private void Start()
        {
            // Initialize game
            Time.timeScale = 1f;
            isPaused = false;
            isGameOver = false;
        }
        
        private void Update()
        {
            // Handle pause input
            if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
            {
                TogglePause();
            }
        }
        
        /// <summary>
        /// Toggles the game pause state.
        /// </summary>
        public void TogglePause()
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
            
            // Update UI
            if (UIManager.Instance != null)
            {
                // Show/hide pause menu
                // UIManager.Instance.ShowPauseMenu(isPaused);
                
                // Show/hide cursor
                Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = isPaused;
            }
        }
        
        /// <summary>
        /// Starts a new game.
        /// </summary>
        public void StartNewGame()
        {
            // Reset game state
            isPaused = false;
            isGameOver = false;
            Time.timeScale = 1f;
            
            // Load game scene
            SceneManager.LoadScene(gameScene);
        }
        
        /// <summary>
        /// Returns to the main menu.
        /// </summary>
        public void ReturnToMainMenu()
        {
            // Reset game state
            isPaused = false;
            isGameOver = false;
            Time.timeScale = 1f;
            
            // Load main menu scene
            SceneManager.LoadScene(mainMenuScene);
        }
        
        /// <summary>
        /// Quits the game.
        /// </summary>
        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        /// <summary>
        /// Ends the game.
        /// </summary>
        /// <param name="success">Whether the player succeeded or failed.</param>
        public void EndGame(bool success)
        {
            isGameOver = true;
            
            // Show game over UI
            if (UIManager.Instance != null)
            {
                // UIManager.Instance.ShowGameOverScreen(success);
                
                // Show cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}