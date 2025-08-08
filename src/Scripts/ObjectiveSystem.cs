using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Citoiba
{
    /// <summary>
    /// Manages the game's objectives and progress.
    /// </summary>
    public class ObjectiveSystem : MonoBehaviour
    {
        [Header("Objectives")]
        [SerializeField] private List<Objective> objectives = new List<Objective>();
        
        [Header("Events")]
        [SerializeField] private UnityEvent<Objective> onObjectiveStarted;
        [SerializeField] private UnityEvent<Objective> onObjectiveCompleted;
        [SerializeField] private UnityEvent onAllObjectivesCompleted;
        
        // Current objective index
        private int currentObjectiveIndex = 0;
        
        // Singleton instance
        public static ObjectiveSystem Instance { get; private set; }
        
        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
        }
        
        private void Start()
        {
            // Start first objective
            if (objectives.Count > 0)
            {
                StartObjective(0);
            }
        }
        
        /// <summary>
        /// Starts the objective at the specified index.
        /// </summary>
        /// <param name="index">The index of the objective to start.</param>
        public void StartObjective(int index)
        {
            if (index < 0 || index >= objectives.Count)
                return;
            
            currentObjectiveIndex = index;
            Objective objective = objectives[currentObjectiveIndex];
            objective.isActive = true;
            
            // Update UI
            if (UIManager.Instance != null)
            {
                UIManager.Instance.SetObjectiveText(objective.description);
            }
            
            // Trigger event
            onObjectiveStarted?.Invoke(objective);
        }
        
        /// <summary>
        /// Completes the current objective and starts the next one.
        /// </summary>
        public void CompleteCurrentObjective()
        {
            if (currentObjectiveIndex < 0 || currentObjectiveIndex >= objectives.Count)
                return;
            
            Objective objective = objectives[currentObjectiveIndex];
            objective.isCompleted = true;
            objective.isActive = false;
            
            // Trigger event
            onObjectiveCompleted?.Invoke(objective);
            
            // Start next objective
            if (currentObjectiveIndex + 1 < objectives.Count)
            {
                StartObjective(currentObjectiveIndex + 1);
            }
            else
            {
                // All objectives completed
                onAllObjectivesCompleted?.Invoke();
                
                // Update UI
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.SetObjectiveText("All objectives completed!");
                }
            }
        }
        
        /// <summary>
        /// Gets the current objective.
        /// </summary>
        /// <returns>The current objective.</returns>
        public Objective GetCurrentObjective()
        {
            if (currentObjectiveIndex < 0 || currentObjectiveIndex >= objectives.Count)
                return null;
            
            return objectives[currentObjectiveIndex];
        }
        
        /// <summary>
        /// Checks if all objectives are completed.
        /// </summary>
        /// <returns>True if all objectives are completed, false otherwise.</returns>
        public bool AreAllObjectivesCompleted()
        {
            foreach (Objective objective in objectives)
            {
                if (!objective.isCompleted)
                    return false;
            }
            
            return true;
        }
    }
    
    /// <summary>
    /// Represents an objective in the game.
    /// </summary>
    [System.Serializable]
    public class Objective
    {
        public string id;
        public string title;
        [TextArea(3, 5)]
        public string description;
        public bool isRequired = true;
        public bool isActive = false;
        public bool isCompleted = false;
        public UnityEvent onStart;
        public UnityEvent onComplete;
        
        /// <summary>
        /// Starts the objective.
        /// </summary>
        public void Start()
        {
            isActive = true;
            onStart?.Invoke();
        }
        
        /// <summary>
        /// Completes the objective.
        /// </summary>
        public void Complete()
        {
            isCompleted = true;
            onComplete?.Invoke();
        }
    }
    
    /// <summary>
    /// Trigger that completes an objective when the player enters it.
    /// </summary>
    public class ObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private string objectiveId;
        [SerializeField] private bool destroyAfterTriggering = true;
        
        private void OnTriggerEnter(Collider other)
        {
            // Check if player entered trigger
            if (other.CompareTag("Player"))
            {
                // Complete objective
                if (ObjectiveSystem.Instance != null)
                {
                    Objective objective = ObjectiveSystem.Instance.GetCurrentObjective();
                    if (objective != null && objective.id == objectiveId)
                    {
                        ObjectiveSystem.Instance.CompleteCurrentObjective();
                        
                        // Destroy trigger if needed
                        if (destroyAfterTriggering)
                        {
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }
}