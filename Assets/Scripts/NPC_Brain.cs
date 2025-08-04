using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class NPC_Brain : MonoBehaviour
{
    [Header("Navigation Settings")]
    [SerializeField] private float waitTimeAtObject = 2f;
    [SerializeField] private float interactionDistance = 1.5f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    private NPC_Navigation navigation;
    private NPC_Moods npcMoods;
    private MoodPriorityManager priorityManager;
    private List<IInteractable> interactableObjects;
    private IInteractable currentTarget;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool hasInitialized = false;
    private float moodIncreaseTimer = 0f;
    private float moodIncreaseInterval = 0.1f;
    
    void Start()
    {
        navigation = GetComponent<NPC_Navigation>();
        npcMoods = GetComponent<NPC_Moods>();
        priorityManager = GetComponent<MoodPriorityManager>();
        
        if (navigation == null)
        {
            Debug.LogError("NPC_Navigation component not found!");
            return;
        }
        
        if (npcMoods == null)
        {
            Debug.LogError("NPC_Moods component not found!");
        }
        
        if (priorityManager == null)
        {
            Debug.LogWarning("MoodPriorityManager component not found! Will use random selection.");
        }
        
        Invoke("StartNavigation", 0.1f);
    }
    
    void Update()
    {
        if (!hasInitialized) return;
        
        if (interactableObjects == null || interactableObjects.Count == 0)
            return;
            
        if (isWaiting)
        {
            HandleWaiting();
        }
        else
        {
            CheckIfReachedTarget();
        }
    }
    
    private void StartNavigation()
    {
        FindInteractableObjects();
        StartNavigationCycle();
        hasInitialized = true;
    }
    
    private void FindInteractableObjects()
    {
        MonoBehaviour[] allMonoBehaviours = FindObjectsOfType<MonoBehaviour>();
        
        interactableObjects = new List<IInteractable>();
        
        foreach (MonoBehaviour mb in allMonoBehaviours)
        {
            if (mb is IInteractable interactable)
            {
                if (interactable.isInteractable)
                {
                    interactableObjects.Add(interactable);
                }
            }
        }
    }
    
    private void StartNavigationCycle()
    {
        if (interactableObjects.Count > 0)
        {
            SetNewRandomTarget();
        }
    }
    
    private void SetNewRandomTarget()
    {
        if (priorityManager != null)
        {
            currentTarget = priorityManager.GetBestTarget(interactableObjects);
            
            if (showDebugInfo)
            {
                Debug.Log($"Priority Manager selected: {currentTarget?.objectName} (Mood: {currentTarget?.moodType})");
            }
        }
        else
        {
            int randomIndex = Random.Range(0, interactableObjects.Count);
            currentTarget = interactableObjects[randomIndex];
            
            if (showDebugInfo)
            {
                Debug.Log($"Random selection: {currentTarget?.objectName} (Mood: {currentTarget?.moodType})");
            }
        }
        
        if (currentTarget != null)
        {
            Vector3 targetPosition = currentTarget.InteractPosition;
            navigation.SetDestination(targetPosition);
        }
        else
        {
            Debug.LogWarning("No target selected! Check if interactable objects are properly set up.");
        }
    }
    
    private void CheckIfReachedTarget()
    {
        if (currentTarget == null) return;
        
        float distanceToTarget = Vector3.Distance(transform.position, currentTarget.InteractPosition);
        
        if (distanceToTarget <= interactionDistance)
        {
            StartWaiting();
            currentTarget.Interact();
        }
    }
    
    private void StartWaiting()
    {
        isWaiting = true;
        waitTimer = waitTimeAtObject;
    }
    
    private void HandleWaiting()
    {
        waitTimer -= Time.deltaTime;
        moodIncreaseTimer += Time.deltaTime;
        
        if (moodIncreaseTimer >= moodIncreaseInterval)
        {
            if (npcMoods != null && currentTarget != null)
            {
                float increasePerInterval = currentTarget.moodIncreaseAmount / (waitTimeAtObject / moodIncreaseInterval);
                npcMoods.IncreaseMood(currentTarget.moodType, increasePerInterval);
            }
            moodIncreaseTimer = 0f;
        }
        
        if (waitTimer <= 0f)
        {
            isWaiting = false;
            moodIncreaseTimer = 0f;
            SetNewRandomTarget();
        }
    }
    
    public void SetWaitTimeAtObject(float time)
    {
        waitTimeAtObject = time;
    }
    
    public void SetInteractionDistance(float distance)
    {
        interactionDistance = distance;
    }
    
    public void SetMoodIncreaseInterval(float interval)
    {
        moodIncreaseInterval = interval;
    }
    
    public void PauseNavigation()
    {
        navigation.PauseWandering();
        isWaiting = false;
    }
    
    public void ResumeNavigation()
    {
        navigation.ResumeWandering();
        if (currentTarget != null)
        {
            navigation.SetDestination(currentTarget.InteractPosition);
        }
    }
    
    public IInteractable GetCurrentTarget()
    {
        return currentTarget;
    }
    
    public List<IInteractable> GetInteractableObjects()
    {
        return interactableObjects;
    }
}
