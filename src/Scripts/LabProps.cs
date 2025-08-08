using UnityEngine;

namespace Citoiba
{
    /// <summary>
    /// Base class for laboratory props and decorations.
    /// </summary>
    public class LabProp : MonoBehaviour
    {
        [Header("Prop Settings")]
        [SerializeField] protected string propName;
        [SerializeField] protected bool isBreakable = false;
        [SerializeField] protected float health = 10f;
        
        [Header("Effects")]
        [SerializeField] protected GameObject breakEffectPrefab;
        [SerializeField] protected AudioClip breakSound;
        
        // Components
        protected AudioSource audioSource;
        
        protected virtual void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // 3D sound
        }
        
        /// <summary>
        /// Applies damage to the prop.
        /// </summary>
        /// <param name="damage">The amount of damage to apply.</param>
        public virtual void TakeDamage(float damage)
        {
            if (!isBreakable)
                return;
            
            health -= damage;
            
            if (health <= 0f)
            {
                Break();
            }
        }
        
        /// <summary>
        /// Breaks the prop.
        /// </summary>
        protected virtual void Break()
        {
            // Play break sound
            if (breakSound != null)
            {
                AudioSource.PlayClipAtPoint(breakSound, transform.position);
            }
            
            // Spawn break effect
            if (breakEffectPrefab != null)
            {
                Instantiate(breakEffectPrefab, transform.position, transform.rotation);
            }
            
            // Destroy the prop
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Represents a light fixture in the laboratory.
    /// </summary>
    public class LightFixture : LabProp
    {
        [Header("Light Settings")]
        [SerializeField] private Light lightSource;
        [SerializeField] private float flickerIntensity = 0.2f;
        [SerializeField] private float flickerSpeed = 5f;
        [SerializeField] private bool isFlickering = false;
        
        private float originalIntensity;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Find light source if not assigned
            if (lightSource == null)
            {
                lightSource = GetComponentInChildren<Light>();
            }
            
            // Cache original intensity
            if (lightSource != null)
            {
                originalIntensity = lightSource.intensity;
            }
        }
        
        private void Update()
        {
            // Flicker light if enabled
            if (isFlickering && lightSource != null)
            {
                float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
                lightSource.intensity = originalIntensity * (1f - flickerIntensity * noise);
            }
        }
        
        /// <summary>
        /// Sets whether the light is flickering.
        /// </summary>
        /// <param name="flickering">Whether the light should flicker.</param>
        public void SetFlickering(bool flickering)
        {
            isFlickering = flickering;
            
            // Reset intensity if not flickering
            if (!isFlickering && lightSource != null)
            {
                lightSource.intensity = originalIntensity;
            }
        }
        
        /// <summary>
        /// Toggles the light on or off.
        /// </summary>
        /// <param name="on">Whether the light should be on.</param>
        public void ToggleLight(bool on)
        {
            if (lightSource != null)
            {
                lightSource.enabled = on;
            }
        }
        
        protected override void Break()
        {
            // Turn off light
            if (lightSource != null)
            {
                lightSource.enabled = false;
            }
            
            base.Break();
        }
    }
    
    /// <summary>
    /// Represents a computer monitor in the laboratory.
    /// </summary>
    public class ComputerMonitor : LabProp, IInteractable
    {
        [Header("Monitor Settings")]
        [SerializeField] private Material screenMaterial;
        [SerializeField] private Texture[] screenTextures;
        [SerializeField] private float cycleTime = 5f;
        [SerializeField] private bool isOn = true;
        [SerializeField] private Color onColor = Color.white;
        [SerializeField] private Color offColor = Color.black;
        
        private int currentTextureIndex = 0;
        private float lastCycleTime;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Find screen material if not assigned
            if (screenMaterial == null)
            {
                Renderer renderer = GetComponentInChildren<Renderer>();
                if (renderer != null && renderer.material.name.Contains("Screen"))
                {
                    screenMaterial = renderer.material;
                }
            }
            
            // Initialize screen
            UpdateScreen();
        }
        
        private void Update()
        {
            // Cycle screen textures if on
            if (isOn && screenTextures != null && screenTextures.Length > 1)
            {
                if (Time.time > lastCycleTime + cycleTime)
                {
                    currentTextureIndex = (currentTextureIndex + 1) % screenTextures.Length;
                    UpdateScreen();
                    lastCycleTime = Time.time;
                }
            }
        }
        
        /// <summary>
        /// Updates the screen appearance.
        /// </summary>
        private void UpdateScreen()
        {
            if (screenMaterial != null)
            {
                // Set color based on power state
                screenMaterial.SetColor("_EmissionColor", isOn ? onColor : offColor);
                
                // Set texture if available
                if (isOn && screenTextures != null && screenTextures.Length > 0)
                {
                    screenMaterial.mainTexture = screenTextures[currentTextureIndex];
                }
            }
        }
        
        /// <summary>
        /// Toggles the monitor on or off.
        /// </summary>
        public void TogglePower()
        {
            isOn = !isOn;
            UpdateScreen();
            
            // Play sound
            if (audioSource != null)
            {
                audioSource.PlayOneShot(isOn ? AudioManager.Instance?.GetComponent<AudioSource>()?.clip : AudioManager.Instance?.GetComponent<AudioSource>()?.clip);
            }
        }
        
        public void Interact()
        {
            TogglePower();
        }
        
        public string GetInteractionPrompt()
        {
            return isOn ? "Press E to turn off" : "Press E to turn on";
        }
        
        protected override void Break()
        {
            // Turn off monitor
            isOn = false;
            UpdateScreen();
            
            base.Break();
        }
    }
    
    /// <summary>
    /// Represents a container that can be opened and closed.
    /// </summary>
    public class Container : LabProp, IInteractable
    {
        [Header("Container Settings")]
        [SerializeField] private bool isOpen = false;
        [SerializeField] private bool isLocked = false;
        [SerializeField] private string requiredKeyId;
        [SerializeField] private Transform lid;
        [SerializeField] private Vector3 openRotation = new Vector3(-90f, 0f, 0f);
        [SerializeField] private float openSpeed = 2f;
        
        [Header("Container Contents")]
        [SerializeField] private GameObject[] contents;
        
        [Header("Audio")]
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip closeSound;
        [SerializeField] private AudioClip lockedSound;
        
        private Quaternion closedRotation;
        private Quaternion targetRotation;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Cache closed rotation
            if (lid != null)
            {
                closedRotation = lid.localRotation;
            }
            
            // Hide contents initially
            foreach (GameObject item in contents)
            {
                if (item != null)
                {
                    item.SetActive(false);
                }
            }
        }
        
        public void Interact()
        {
            // Check if locked
            if (isLocked)
            {
                // Check for key
                if (!string.IsNullOrEmpty(requiredKeyId) && Inventory.Instance != null && Inventory.Instance.HasItem(requiredKeyId))
                {
                    isLocked = false;
                }
                else
                {
                    // Play locked sound
                    if (lockedSound != null)
                    {
                        audioSource.PlayOneShot(lockedSound);
                    }
                    return;
                }
            }
            
            // Toggle container state
            isOpen = !isOpen;
            
            // Play sound
            if (isOpen && openSound != null)
            {
                audioSource.PlayOneShot(openSound);
            }
            else if (!isOpen && closeSound != null)
            {
                audioSource.PlayOneShot(closeSound);
            }
            
            // Animate lid
            if (lid != null)
            {
                targetRotation = isOpen ? Quaternion.Euler(openRotation) : closedRotation;
                StartCoroutine(AnimateLid());
            }
            
            // Show/hide contents
            foreach (GameObject item in contents)
            {
                if (item != null)
                {
                    item.SetActive(isOpen);
                }
            }
        }
        
        public string GetInteractionPrompt()
        {
            if (isLocked)
            {
                if (!string.IsNullOrEmpty(requiredKeyId) && Inventory.Instance != null && Inventory.Instance.HasItem(requiredKeyId))
                {
                    return $"Press E to unlock with {requiredKeyId}";
                }
                return "Locked";
            }
            
            return isOpen ? "Press E to close" : "Press E to open";
        }
        
        /// <summary>
        /// Animates the lid opening or closing.
        /// </summary>
        private System.Collections.IEnumerator AnimateLid()
        {
            float time = 0f;
            Quaternion startRotation = lid.localRotation;
            
            while (time < 1f)
            {
                lid.localRotation = Quaternion.Slerp(startRotation, targetRotation, time);
                time += Time.deltaTime * openSpeed;
                yield return null;
            }
            
            // Ensure lid reaches final position
            lid.localRotation = targetRotation;
        }
    }
}