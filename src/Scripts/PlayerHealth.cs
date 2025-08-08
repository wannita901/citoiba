using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Manages the player's health and damage.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private float regenerationRate = 5f;
        [SerializeField] private float regenerationDelay = 5f;
        
        [Header("Damage Effects")]
        [SerializeField] private AudioClip damageSound;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private GameObject bloodEffectPrefab;
        
        [Header("Events")]
        [SerializeField] private UnityEvent onDeath;
        
        // Components
        private AudioSource audioSource;
        
        // Timers
        private float lastDamageTime;
        private bool isDead = false;
        
        private void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f; // 2D sound
            
            // Initialize health
            currentHealth = maxHealth;
        }
        
        private void Update()
        {
            // Regenerate health
            if (currentHealth < maxHealth && Time.time > lastDamageTime + regenerationDelay && !isDead)
            {
                currentHealth += regenerationRate * Time.deltaTime;
                currentHealth = Mathf.Min(currentHealth, maxHealth);
                
                // Update UI
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
                }
            }
        }
        
        /// <summary>
        /// Applies damage to the player.
        /// </summary>
        /// <param name="amount">The amount of damage to apply.</param>
        /// <param name="damageSource">The source of the damage.</param>
        public void TakeDamage(float amount, GameObject damageSource = null)
        {
            if (isDead)
                return;
            
            // Apply damage
            currentHealth -= amount;
            lastDamageTime = Time.time;
            
            // Play damage sound
            if (damageSound != null)
            {
                audioSource.PlayOneShot(damageSound);
            }
            
            // Spawn blood effect
            if (bloodEffectPrefab != null)
            {
                Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
            }
            
            // Update UI
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
            }
            
            // Check for death
            if (currentHealth <= 0f)
            {
                Die();
            }
        }
        
        /// <summary>
        /// Heals the player.
        /// </summary>
        /// <param name="amount">The amount of health to restore.</param>
        public void Heal(float amount)
        {
            if (isDead)
                return;
            
            // Apply healing
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            
            // Update UI
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
            }
        }
        
        /// <summary>
        /// Kills the player.
        /// </summary>
        private void Die()
        {
            if (isDead)
                return;
            
            isDead = true;
            
            // Play death sound
            if (deathSound != null)
            {
                audioSource.PlayOneShot(deathSound);
            }
            
            // Trigger death event
            onDeath?.Invoke();
            
            // End game
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame(false);
            }
        }
    }
}