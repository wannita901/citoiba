using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Citoiba
{
    /// <summary>
    /// Manages all audio in the game.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;
        
        [Header("Audio Clips")]
        [SerializeField] private AudioClip mainMenuMusic;
        [SerializeField] private AudioClip gameplayMusic;
        [SerializeField] private AudioClip laboratoryAmbience;
        
        [Header("Audio Mixer")]
        [SerializeField] private AudioMixer audioMixer;
        
        [Header("Sound Effects")]
        [SerializeField] private List<SoundEffect> soundEffects = new List<SoundEffect>();
        
        // Dictionary for quick sound effect lookup
        private Dictionary<string, AudioClip> soundEffectDictionary = new Dictionary<string, AudioClip>();
        
        // Singleton instance
        public static AudioManager Instance { get; private set; }
        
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
            
            // Create audio sources if not assigned
            if (musicSource == null)
            {
                GameObject musicObj = new GameObject("Music Source");
                musicObj.transform.parent = transform;
                musicSource = musicObj.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.spatialBlend = 0f; // 2D sound
            }
            
            if (ambienceSource == null)
            {
                GameObject ambienceObj = new GameObject("Ambience Source");
                ambienceObj.transform.parent = transform;
                ambienceSource = ambienceObj.AddComponent<AudioSource>();
                ambienceSource.loop = true;
                ambienceSource.spatialBlend = 0f; // 2D sound
            }
            
            if (sfxSource == null)
            {
                GameObject sfxObj = new GameObject("SFX Source");
                sfxObj.transform.parent = transform;
                sfxSource = sfxObj.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.spatialBlend = 0f; // 2D sound
            }
            
            // Initialize sound effect dictionary
            foreach (SoundEffect soundEffect in soundEffects)
            {
                if (soundEffect.clip != null && !string.IsNullOrEmpty(soundEffect.id))
                {
                    soundEffectDictionary[soundEffect.id] = soundEffect.clip;
                }
            }
        }
        
        private void Start()
        {
            // Set initial volume
            SetVolume(PlayerPrefs.GetFloat("Volume", 0.75f));
        }
        
        /// <summary>
        /// Plays the main menu music.
        /// </summary>
        public void PlayMainMenuMusic()
        {
            if (mainMenuMusic != null && musicSource != null)
            {
                musicSource.clip = mainMenuMusic;
                musicSource.Play();
            }
        }
        
        /// <summary>
        /// Plays the gameplay music.
        /// </summary>
        public void PlayGameplayMusic()
        {
            if (gameplayMusic != null && musicSource != null)
            {
                musicSource.clip = gameplayMusic;
                musicSource.Play();
            }
        }
        
        /// <summary>
        /// Plays the laboratory ambience.
        /// </summary>
        public void PlayLaboratoryAmbience()
        {
            if (laboratoryAmbience != null && ambienceSource != null)
            {
                ambienceSource.clip = laboratoryAmbience;
                ambienceSource.Play();
            }
        }
        
        /// <summary>
        /// Plays a sound effect by ID.
        /// </summary>
        /// <param name="soundId">The ID of the sound effect to play.</param>
        public void PlaySoundEffect(string soundId)
        {
            if (sfxSource != null && soundEffectDictionary.TryGetValue(soundId, out AudioClip clip))
            {
                sfxSource.PlayOneShot(clip);
            }
        }
        
        /// <summary>
        /// Plays a sound effect at a specific position in 3D space.
        /// </summary>
        /// <param name="soundId">The ID of the sound effect to play.</param>
        /// <param name="position">The position to play the sound at.</param>
        public void PlaySoundEffectAtPosition(string soundId, Vector3 position)
        {
            if (soundEffectDictionary.TryGetValue(soundId, out AudioClip clip))
            {
                AudioSource.PlayClipAtPoint(clip, position);
            }
        }
        
        /// <summary>
        /// Sets the master volume.
        /// </summary>
        /// <param name="volume">The volume level (0-1).</param>
        public void SetVolume(float volume)
        {
            // Convert to decibels
            float decibelValue = Mathf.Log10(Mathf.Max(0.0001f, volume)) * 20f;
            
            // Set mixer volume
            if (audioMixer != null)
            {
                audioMixer.SetFloat("MasterVolume", decibelValue);
            }
            
            // Set individual source volumes as fallback
            if (musicSource != null)
                musicSource.volume = volume;
            
            if (ambienceSource != null)
                ambienceSource.volume = volume;
            
            if (sfxSource != null)
                sfxSource.volume = volume;
        }
        
        /// <summary>
        /// Stops all audio.
        /// </summary>
        public void StopAllAudio()
        {
            if (musicSource != null)
                musicSource.Stop();
            
            if (ambienceSource != null)
                ambienceSource.Stop();
        }
    }
    
    /// <summary>
    /// Represents a sound effect with an ID and audio clip.
    /// </summary>
    [System.Serializable]
    public class SoundEffect
    {
        public string id;
        public AudioClip clip;
    }
}