using System.Collections.Generic;
using UnityEngine;

namespace Citoiba
{
    /// <summary>
    /// Manages the laboratory environment and interactive elements.
    /// </summary>
    public class LaboratoryManager : MonoBehaviour
    {
        [Header("Laboratory Settings")]
        [SerializeField] private Light[] mainLights;
        [SerializeField] private Light[] emergencyLights;
        [SerializeField] private AudioClip ambientSound;
        [SerializeField] private AudioClip alarmSound;
        
        [Header("Interactive Elements")]
        [SerializeField] private InteractableObject[] interactiveObjects;
        [SerializeField] private Door[] doors;
        
        // Audio source for ambient sounds
        private AudioSource ambientAudioSource;
        
        // Laboratory state
        private bool isEmergencyMode = false;
        
        private void Awake()
        {
            // Set up audio source
            ambientAudioSource = gameObject.AddComponent<AudioSource>();
            ambientAudioSource.loop = true;
            ambientAudioSource.spatialBlend = 0f; // 2D sound
            ambientAudioSource.volume = 0.5f;
            
            // Initialize interactive objects
            if (interactiveObjects == null || interactiveObjects.Length == 0)
            {
                interactiveObjects = FindObjectsOfType<InteractableObject>();
            }
            
            // Initialize doors
            if (doors == null || doors.Length == 0)
            {
                doors = FindObjectsOfType<Door>();
            }
        }
        
        private void Start()
        {
            // Start with normal lighting
            SetEmergencyMode(false);
            
            // Play ambient sound
            if (ambientSound != null)
            {
                ambientAudioSource.clip = ambientSound;
                ambientAudioSource.Play();
            }
        }
        
        /// <summary>
        /// Sets the laboratory to emergency mode or normal mode.
        /// </summary>
        /// <param name="emergency">Whether to enable emergency mode.</param>
        public void SetEmergencyMode(bool emergency)
        {
            isEmergencyMode = emergency;
            
            // Update lights
            foreach (Light light in mainLights)
            {
                if (light != null)
                {
                    light.enabled = !emergency;
                }
            }
            
            foreach (Light light in emergencyLights)
            {
                if (light != null)
                {
                    light.enabled = emergency;
                    
                    // Make emergency lights flicker
                    if (emergency)
                    {
                        StartCoroutine(FlickerLight(light));
                    }
                }
            }
            
            // Update sound
            if (emergency && alarmSound != null)
            {
                ambientAudioSource.clip = alarmSound;
                ambientAudioSource.Play();
            }
            else if (!emergency && ambientSound != null)
            {
                ambientAudioSource.clip = ambientSound;
                ambientAudioSource.Play();
            }
        }
        
        /// <summary>
        /// Makes a light flicker randomly.
        /// </summary>
        private System.Collections.IEnumerator FlickerLight(Light light)
        {
            float originalIntensity = light.intensity;
            
            while (isEmergencyMode)
            {
                // Random flicker
                light.intensity = originalIntensity * Random.Range(0.5f, 1.0f);
                
                // Wait for a random time
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            }
            
            // Reset intensity
            light.intensity = originalIntensity;
        }
        
        /// <summary>
        /// Locks or unlocks all doors in the laboratory.
        /// </summary>
        /// <param name="locked">Whether to lock the doors.</param>
        public void SetAllDoorsLocked(bool locked)
        {
            foreach (Door door in doors)
            {
                if (door != null)
                {
                    door.SetLocked(locked);
                }
            }
        }
    }
    
    /// <summary>
    /// Represents a door in the laboratory.
    /// </summary>
    [System.Serializable]
    public class Door : MonoBehaviour, IInteractable
    {
        [Header("Door Settings")]
        [SerializeField] private bool isLocked = false;
        [SerializeField] private bool isOpen = false;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openSpeed = 2f;
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip closeSound;
        [SerializeField] private AudioClip lockedSound;
        
        // Components
        private AudioSource audioSource;
        private Quaternion closedRotation;
        private Quaternion openRotation;
        
        private void Awake()
        {
            // Set up audio source
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f; // 3D sound
            
            // Cache rotations
            closedRotation = transform.rotation;
            openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0f, openAngle, 0f));
        }
        
        public void Interact()
        {
            if (isLocked)
            {
                // Play locked sound
                if (lockedSound != null)
                {
                    audioSource.PlayOneShot(lockedSound);
                }
                return;
            }
            
            // Toggle door state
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
            
            // Animate door
            StartCoroutine(AnimateDoor());
        }
        
        public string GetInteractionPrompt()
        {
            return isLocked ? "Door is locked" : (isOpen ? "Press E to close" : "Press E to open");
        }
        
        /// <summary>
        /// Sets whether the door is locked.
        /// </summary>
        /// <param name="locked">Whether to lock the door.</param>
        public void SetLocked(bool locked)
        {
            isLocked = locked;
        }
        
        /// <summary>
        /// Animates the door opening or closing.
        /// </summary>
        private System.Collections.IEnumerator AnimateDoor()
        {
            Quaternion targetRotation = isOpen ? openRotation : closedRotation;
            float time = 0f;
            
            while (time < 1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, time);
                time += Time.deltaTime * openSpeed;
                yield return null;
            }
            
            // Ensure door reaches final position
            transform.rotation = targetRotation;
        }
    }
}