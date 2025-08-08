using UnityEngine;
using UnityEngine.AI;

namespace Citoiba
{
    /// <summary>
    /// Base class for enemy AI behavior.
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] protected string enemyName;
        [SerializeField] protected float health = 100f;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected float attackRange = 2f;
        [SerializeField] protected float attackCooldown = 1.5f;
        
        [Header("Detection Settings")]
        [SerializeField] protected float detectionRadius = 10f;
        [SerializeField] protected float fieldOfView = 90f;
        [SerializeField] protected LayerMask playerLayer;
        [SerializeField] protected LayerMask obstacleLayer;
        
        [Header("Patrol Settings")]
        [SerializeField] protected Transform[] patrolPoints;
        [SerializeField] protected float patrolWaitTime = 2f;
        
        [Header("Audio")]
        [SerializeField] protected AudioClip idleSound;
        [SerializeField] protected AudioClip alertSound;
        [SerializeField] protected AudioClip attackSound;
        [SerializeField] protected AudioClip hurtSound;
        [SerializeField] protected AudioClip deathSound;
        
        // Components
        protected NavMeshAgent navMeshAgent;
        protected Animator animator;
        protected AudioSource audioSource;
        
        // State
        protected enum EnemyState { Patrol, Chase, Attack, Stunned, Dead }
        protected EnemyState currentState = EnemyState.Patrol;
        protected Transform playerTransform;
        protected int currentPatrolIndex = 0;
        protected float lastAttackTime;
        protected float stunEndTime;
        protected bool isAlerted = false;
        
        protected virtual void Awake()
        {
            // Get components
            navMeshAgent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            
            // Find player
            playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            
            // Set up audio source
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.spatialBlend = 1f; // 3D sound
            }
        }
        
        protected virtual void Start()
        {
            // Start patrolling
            if (patrolPoints.Length > 0)
            {
                SetDestination(patrolPoints[0].position);
            }
        }
        
        protected virtual void Update()
        {
            // State machine
            switch (currentState)
            {
                case EnemyState.Patrol:
                    UpdatePatrolState();
                    break;
                case EnemyState.Chase:
                    UpdateChaseState();
                    break;
                case EnemyState.Attack:
                    UpdateAttackState();
                    break;
                case EnemyState.Stunned:
                    UpdateStunnedState();
                    break;
                case EnemyState.Dead:
                    // Do nothing
                    break;
            }
            
            // Check for player detection
            if (currentState != EnemyState.Dead && currentState != EnemyState.Stunned)
            {
                CheckForPlayerDetection();
            }
        }
        
        /// <summary>
        /// Updates the patrol state.
        /// </summary>
        protected virtual void UpdatePatrolState()
        {
            // Check if reached destination
            if (navMeshAgent.enabled && !navMeshAgent.pathPending && navMeshAgent.remainingDistance < 0.5f)
            {
                // Wait at patrol point
                StartCoroutine(WaitAtPatrolPoint());
            }
            
            // Play idle animation
            if (animator != null)
            {
                animator.SetBool("IsWalking", navMeshAgent.velocity.magnitude > 0.1f);
                animator.SetBool("IsChasing", false);
                animator.SetBool("IsAttacking", false);
            }
            
            // Play idle sound occasionally
            if (idleSound != null && !audioSource.isPlaying && Random.value < 0.001f)
            {
                audioSource.PlayOneShot(idleSound);
            }
        }
        
        /// <summary>
        /// Updates the chase state.
        /// </summary>
        protected virtual void UpdateChaseState()
        {
            if (playerTransform != null)
            {
                // Update destination to player position
                SetDestination(playerTransform.position);
                
                // Check if within attack range
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
                if (distanceToPlayer <= attackRange)
                {
                    currentState = EnemyState.Attack;
                }
                
                // Play chase animation
                if (animator != null)
                {
                    animator.SetBool("IsWalking", false);
                    animator.SetBool("IsChasing", true);
                    animator.SetBool("IsAttacking", false);
                }
            }
            else
            {
                // Lost player, go back to patrol
                currentState = EnemyState.Patrol;
            }
        }
        
        /// <summary>
        /// Updates the attack state.
        /// </summary>
        protected virtual void UpdateAttackState()
        {
            if (playerTransform != null)
            {
                // Face player
                Vector3 direction = playerTransform.position - transform.position;
                direction.y = 0f;
                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
                
                // Check if still within attack range
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
                if (distanceToPlayer > attackRange)
                {
                    currentState = EnemyState.Chase;
                    return;
                }
                
                // Attack if cooldown elapsed
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                }
                
                // Play attack animation
                if (animator != null)
                {
                    animator.SetBool("IsWalking", false);
                    animator.SetBool("IsChasing", false);
                    animator.SetBool("IsAttacking", true);
                }
            }
            else
            {
                // Lost player, go back to patrol
                currentState = EnemyState.Patrol;
            }
        }
        
        /// <summary>
        /// Updates the stunned state.
        /// </summary>
        protected virtual void UpdateStunnedState()
        {
            // Check if stun duration elapsed
            if (Time.time >= stunEndTime)
            {
                // Return to patrol state
                currentState = EnemyState.Patrol;
                
                // Resume navigation
                if (navMeshAgent != null)
                {
                    navMeshAgent.isStopped = false;
                }
                
                // Update animation
                if (animator != null)
                {
                    animator.SetBool("IsStunned", false);
                }
            }
        }
        
        /// <summary>
        /// Checks if the player is detected.
        /// </summary>
        protected virtual void CheckForPlayerDetection()
        {
            if (playerTransform == null)
                return;
            
            // Check distance
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            if (distanceToPlayer <= detectionRadius)
            {
                // Check if player is in field of view
                Vector3 directionToPlayer = playerTransform.position - transform.position;
                float angle = Vector3.Angle(transform.forward, directionToPlayer);
                
                if (angle <= fieldOfView * 0.5f)
                {
                    // Check if line of sight is clear
                    if (!Physics.Raycast(transform.position + Vector3.up, directionToPlayer.normalized, distanceToPlayer, obstacleLayer))
                    {
                        // Player detected
                        if (!isAlerted)
                        {
                            isAlerted = true;
                            
                            // Play alert sound
                            if (alertSound != null)
                            {
                                audioSource.PlayOneShot(alertSound);
                            }
                        }
                        
                        // Chase player
                        currentState = EnemyState.Chase;
                    }
                }
            }
        }
        
        /// <summary>
        /// Waits at a patrol point before moving to the next one.
        /// </summary>
        protected virtual System.Collections.IEnumerator WaitAtPatrolPoint()
        {
            // Stop movement
            if (navMeshAgent != null)
            {
                navMeshAgent.isStopped = true;
            }
            
            // Wait
            yield return new WaitForSeconds(patrolWaitTime);
            
            // Resume movement
            if (navMeshAgent != null)
            {
                navMeshAgent.isStopped = false;
            }
            
            // Move to next patrol point
            if (patrolPoints.Length > 0)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }
        
        /// <summary>
        /// Sets the destination for the NavMeshAgent.
        /// </summary>
        /// <param name="destination">The destination position.</param>
        protected virtual void SetDestination(Vector3 destination)
        {
            if (navMeshAgent != null && navMeshAgent.enabled)
            {
                navMeshAgent.SetDestination(destination);
            }
        }
        
        /// <summary>
        /// Performs an attack.
        /// </summary>
        protected virtual void Attack()
        {
            lastAttackTime = Time.time;
            
            // Play attack sound
            if (attackSound != null)
            {
                audioSource.PlayOneShot(attackSound);
            }
            
            // Deal damage to player if in range
            if (playerTransform != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
                if (distanceToPlayer <= attackRange)
                {
                    PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.TakeDamage(damage, gameObject);
                    }
                }
            }
        }
        
        /// <summary>
        /// Applies damage to the enemy.
        /// </summary>
        /// <param name="amount">The amount of damage to apply.</param>
        public virtual void TakeDamage(float amount)
        {
            if (currentState == EnemyState.Dead)
                return;
            
            health -= amount;
            
            // Play hurt sound
            if (hurtSound != null)
            {
                audioSource.PlayOneShot(hurtSound);
            }
            
            // Check for death
            if (health <= 0f)
            {
                Die();
            }
        }
        
        /// <summary>
        /// Stuns the enemy for a duration.
        /// </summary>
        /// <param name="duration">The duration of the stun in seconds.</param>
        public virtual void Stun(float duration)
        {
            if (currentState == EnemyState.Dead)
                return;
            
            currentState = EnemyState.Stunned;
            stunEndTime = Time.time + duration;
            
            // Stop movement
            if (navMeshAgent != null)
            {
                navMeshAgent.isStopped = true;
            }
            
            // Play stun animation
            if (animator != null)
            {
                animator.SetBool("IsStunned", true);
            }
        }
        
        /// <summary>
        /// Kills the enemy.
        /// </summary>
        protected virtual void Die()
        {
            currentState = EnemyState.Dead;
            
            // Play death sound
            if (deathSound != null)
            {
                audioSource.PlayOneShot(deathSound);
            }
            
            // Play death animation
            if (animator != null)
            {
                animator.SetTrigger("Die");
            }
            
            // Disable components
            if (navMeshAgent != null)
            {
                navMeshAgent.enabled = false;
            }
            
            // Disable collider
            Collider collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
            
            // Destroy after delay
            Destroy(gameObject, 5f);
        }
        
        /// <summary>
        /// Draws gizmos for visualization in the editor.
        /// </summary>
        protected virtual void OnDrawGizmosSelected()
        {
            // Draw detection radius
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            
            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            // Draw field of view
            Gizmos.color = Color.blue;
            float halfFOV = fieldOfView * 0.5f;
            Vector3 leftDirection = Quaternion.Euler(0, -halfFOV, 0) * transform.forward;
            Vector3 rightDirection = Quaternion.Euler(0, halfFOV, 0) * transform.forward;
            Gizmos.DrawRay(transform.position + Vector3.up, leftDirection * detectionRadius);
            Gizmos.DrawRay(transform.position + Vector3.up, rightDirection * detectionRadius);
        }
    }
    
    /// <summary>
    /// Security robot enemy that patrols and attacks the player.
    /// </summary>
    public class SecurityRobot : EnemyAI
    {
        [Header("Robot Settings")]
        [SerializeField] private float electricityDamage = 15f;
        [SerializeField] private float electricityRadius = 3f;
        [SerializeField] private GameObject electricityEffectPrefab;
        
        protected override void Attack()
        {
            base.Attack();
            
            // Spawn electricity effect
            if (electricityEffectPrefab != null)
            {
                Instantiate(electricityEffectPrefab, transform.position, Quaternion.identity);
            }
            
            // Deal area damage
            Collider[] colliders = Physics.OverlapSphere(transform.position, electricityRadius, playerLayer);
            foreach (Collider collider in colliders)
            {
                PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(electricityDamage, gameObject);
                }
            }
        }
    }
}