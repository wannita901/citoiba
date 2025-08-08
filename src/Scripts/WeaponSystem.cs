using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Base class for weapons in the game.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] protected string weaponName;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected float range = 100f;
        [SerializeField] protected float fireRate = 1f;
        [SerializeField] protected bool isAutomatic = false;
        
        [Header("Ammo Settings")]
        [SerializeField] protected int maxAmmo = 10;
        [SerializeField] protected int currentAmmo;
        [SerializeField] protected float reloadTime = 2f;
        [SerializeField] protected string ammoType;
        
        [Header("Effects")]
        [SerializeField] protected GameObject muzzleFlashPrefab;
        [SerializeField] protected GameObject impactEffectPrefab;
        [SerializeField] protected LineRenderer bulletTrail;
        [SerializeField] protected Transform muzzlePoint;
        
        [Header("Audio")]
        [SerializeField] protected AudioClip fireSound;
        [SerializeField] protected AudioClip reloadSound;
        [SerializeField] protected AudioClip emptySound;
        
        [Header("Animation")]
        [SerializeField] protected Animator weaponAnimator;
        [SerializeField] protected string fireAnimationTrigger = "Fire";
        [SerializeField] protected string reloadAnimationTrigger = "Reload";
        
        [Header("Events")]
        [SerializeField] protected UnityEvent onFire;
        [SerializeField] protected UnityEvent onReload;
        [SerializeField] protected UnityEvent onEmpty;
        
        // Components
        protected AudioSource audioSource;
        protected Camera playerCamera;
        
        // State
        protected bool isReloading = false;
        protected float nextFireTime = 0f;
        
        protected virtual void Awake()
        {
            // Set up audio source
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.spatialBlend = 1f; // 3D sound
            }
            
            // Get player camera
            playerCamera = GetComponentInParent<Camera>();
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }
            
            // Initialize ammo
            currentAmmo = maxAmmo;
        }
        
        protected virtual void Update()
        {
            // Check for fire input
            if (isAutomatic)
            {
                if (Input.GetButton("Fire1"))
                {
                    TryFire();
                }
            }
            else
            {
                if (Input.GetButtonDown("Fire1"))
                {
                    TryFire();
                }
            }
            
            // Check for reload input
            if (Input.GetKeyDown(KeyCode.R))
            {
                TryReload();
            }
        }
        
        /// <summary>
        /// Tries to fire the weapon.
        /// </summary>
        protected virtual void TryFire()
        {
            // Check if can fire
            if (isReloading || Time.time < nextFireTime)
                return;
            
            // Check ammo
            if (currentAmmo <= 0)
            {
                // Play empty sound
                if (emptySound != null)
                {
                    audioSource.PlayOneShot(emptySound);
                }
                
                // Trigger event
                onEmpty?.Invoke();
                
                return;
            }
            
            // Fire weapon
            Fire();
            
            // Update state
            nextFireTime = Time.time + 1f / fireRate;
            currentAmmo--;
            
            // Update UI
            UpdateUI();
        }
        
        /// <summary>
        /// Fires the weapon.
        /// </summary>
        protected virtual void Fire()
        {
            // Play fire sound
            if (fireSound != null)
            {
                audioSource.PlayOneShot(fireSound);
            }
            
            // Play fire animation
            if (weaponAnimator != null)
            {
                weaponAnimator.SetTrigger(fireAnimationTrigger);
            }
            
            // Show muzzle flash
            if (muzzleFlashPrefab != null && muzzlePoint != null)
            {
                GameObject muzzleFlash = Instantiate(muzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation);
                Destroy(muzzleFlash, 0.05f);
            }
            
            // Perform raycast
            if (playerCamera != null)
            {
                Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                if (Physics.Raycast(ray, out RaycastHit hit, range))
                {
                    // Show impact effect
                    if (impactEffectPrefab != null)
                    {
                        GameObject impactEffect = Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                        Destroy(impactEffect, 2f);
                    }
                    
                    // Show bullet trail
                    if (bulletTrail != null)
                    {
                        StartCoroutine(ShowBulletTrail(muzzlePoint.position, hit.point));
                    }
                    
                    // Apply damage
                    EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                    }
                    
                    // Apply force to rigidbody
                    Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.AddForceAtPosition(ray.direction * 500f, hit.point);
                    }
                    
                    // Break breakable objects
                    LabProp prop = hit.collider.GetComponent<LabProp>();
                    if (prop != null)
                    {
                        prop.TakeDamage(damage);
                    }
                }
                else
                {
                    // Show bullet trail to max range
                    if (bulletTrail != null)
                    {
                        Vector3 endPoint = ray.origin + ray.direction * range;
                        StartCoroutine(ShowBulletTrail(muzzlePoint.position, endPoint));
                    }
                }
            }
            
            // Trigger event
            onFire?.Invoke();
        }
        
        /// <summary>
        /// Tries to reload the weapon.
        /// </summary>
        protected virtual void TryReload()
        {
            // Check if can reload
            if (isReloading || currentAmmo == maxAmmo)
                return;
            
            // Start reloading
            StartCoroutine(Reload());
        }
        
        /// <summary>
        /// Reloads the weapon.
        /// </summary>
        protected virtual System.Collections.IEnumerator Reload()
        {
            isReloading = true;
            
            // Play reload sound
            if (reloadSound != null)
            {
                audioSource.PlayOneShot(reloadSound);
            }
            
            // Play reload animation
            if (weaponAnimator != null)
            {
                weaponAnimator.SetTrigger(reloadAnimationTrigger);
            }
            
            // Trigger event
            onReload?.Invoke();
            
            // Wait for reload time
            yield return new WaitForSeconds(reloadTime);
            
            // Restore ammo
            // In a real implementation, this would check inventory for ammo
            currentAmmo = maxAmmo;
            
            // Update UI
            UpdateUI();
            
            isReloading = false;
        }
        
        /// <summary>
        /// Shows a bullet trail from start to end position.
        /// </summary>
        /// <param name="startPos">The start position of the trail.</param>
        /// <param name="endPos">The end position of the trail.</param>
        protected virtual System.Collections.IEnumerator ShowBulletTrail(Vector3 startPos, Vector3 endPos)
        {
            bulletTrail.enabled = true;
            bulletTrail.SetPosition(0, startPos);
            bulletTrail.SetPosition(1, endPos);
            
            yield return new WaitForSeconds(0.05f);
            
            bulletTrail.enabled = false;
        }
        
        /// <summary>
        /// Updates the UI with current weapon information.
        /// </summary>
        protected virtual void UpdateUI()
        {
            // Update UI if needed
            // This would be implemented in a UI manager
        }
        
        /// <summary>
        /// Gets the current ammo count.
        /// </summary>
        /// <returns>The current ammo count.</returns>
        public int GetCurrentAmmo()
        {
            return currentAmmo;
        }
        
        /// <summary>
        /// Gets the maximum ammo count.
        /// </summary>
        /// <returns>The maximum ammo count.</returns>
        public int GetMaxAmmo()
        {
            return maxAmmo;
        }
        
        /// <summary>
        /// Gets the weapon name.
        /// </summary>
        /// <returns>The weapon name.</returns>
        public string GetWeaponName()
        {
            return weaponName;
        }
    }
    
    /// <summary>
    /// Manages the player's weapons.
    /// </summary>
    public class WeaponManager : MonoBehaviour
    {
        [Header("Weapons")]
        [SerializeField] private Weapon[] weapons;
        [SerializeField] private int currentWeaponIndex = 0;
        
        [Header("Weapon Switching")]
        [SerializeField] private float switchTime = 0.5f;
        
        // State
        private bool isSwitching = false;
        
        private void Start()
        {
            // Initialize weapons
            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i] != null)
                {
                    weapons[i].gameObject.SetActive(i == currentWeaponIndex);
                }
            }
        }
        
        private void Update()
        {
            // Check for weapon switch input
            if (!isSwitching)
            {
                // Number keys
                for (int i = 0; i < weapons.Length; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    {
                        SwitchWeapon(i);
                        break;
                    }
                }
                
                // Mouse wheel
                float scrollWheel = Input.GetAxis("Mouse ScrollWheel");
                if (scrollWheel > 0f)
                {
                    SwitchWeapon((currentWeaponIndex + 1) % weapons.Length);
                }
                else if (scrollWheel < 0f)
                {
                    SwitchWeapon((currentWeaponIndex - 1 + weapons.Length) % weapons.Length);
                }
            }
        }
        
        /// <summary>
        /// Switches to the weapon at the specified index.
        /// </summary>
        /// <param name="index">The index of the weapon to switch to.</param>
        public void SwitchWeapon(int index)
        {
            if (index < 0 || index >= weapons.Length || index == currentWeaponIndex || isSwitching)
                return;
            
            StartCoroutine(SwitchWeaponCoroutine(index));
        }
        
        /// <summary>
        /// Coroutine for switching weapons.
        /// </summary>
        /// <param name="index">The index of the weapon to switch to.</param>
        private System.Collections.IEnumerator SwitchWeaponCoroutine(int index)
        {
            isSwitching = true;
            
            // Disable current weapon
            if (weapons[currentWeaponIndex] != null)
            {
                weapons[currentWeaponIndex].gameObject.SetActive(false);
            }
            
            // Wait for switch time
            yield return new WaitForSeconds(switchTime);
            
            // Enable new weapon
            currentWeaponIndex = index;
            if (weapons[currentWeaponIndex] != null)
            {
                weapons[currentWeaponIndex].gameObject.SetActive(true);
            }
            
            isSwitching = false;
        }
        
        /// <summary>
        /// Gets the current weapon.
        /// </summary>
        /// <returns>The current weapon.</returns>
        public Weapon GetCurrentWeapon()
        {
            if (currentWeaponIndex >= 0 && currentWeaponIndex < weapons.Length)
            {
                return weapons[currentWeaponIndex];
            }
            
            return null;
        }
    }
}