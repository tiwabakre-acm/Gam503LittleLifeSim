using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MoodPriorityManager : MonoBehaviour
{
    [Header("Priority Weights")]
    [SerializeField] public float energyWeight = 4.0f;    // Highest priority
    [SerializeField] public float funWeight = 3.0f;       // Second priority
    [SerializeField] public float creativityWeight = 2.0f; // Third priority
    [SerializeField] public float cleanlinessWeight = 1.0f; // Lowest priority

    [Header("Mood Thresholds")]
    [SerializeField] private float criticalMoodThreshold = 30f;
    [SerializeField] private float lowMoodThreshold = 50f;

    public enum PriorityMode
    {
        Default_NPCmode,
        allMoodsAbove50,
        PrioritizeFun,
        PrioritizeSleep,
        PrioritizeCleanliness,
        PrioritizeCreativity
    }

    public PriorityMode currentMode = PriorityMode.Default_NPCmode;

    private NPC_Moods npcMoods;
    private MotivationManager motivationManager;
    private List<IInteractable> availableObjects;

    void Start()
    {
        npcMoods = GetComponent<NPC_Moods>();
        motivationManager = GetComponent<MotivationManager>();
    }

    private void Update()
    {

        if (motivationManager != null)
        {
           
            if (motivationManager.Motivation_value != null && motivationManager.Motivation_value.Length >= 4)
            {
                motivationManager.Motivation_value[0].text = funWeight.ToString();
                motivationManager.Motivation_value[1].text = creativityWeight.ToString();
                motivationManager.Motivation_value[2].text = cleanlinessWeight.ToString();
                motivationManager.Motivation_value[3].text = energyWeight.ToString();
            }

            if (motivationManager.motivations != null && motivationManager.motivations.Length >= 4)
            {
                funWeight = motivationManager.motivations[0].value;
                creativityWeight = motivationManager.motivations[1].value;
                cleanlinessWeight = motivationManager.motivations[2].value;
                energyWeight = motivationManager.motivations[3].value;
            }
        }
    }

    public IInteractable GetBestTarget(List<IInteractable> interactableObjects)
    {
        if (interactableObjects == null || interactableObjects.Count == 0)
            return null;

        availableObjects = interactableObjects;
        
        switch (currentMode)
        {
            case PriorityMode.Default_NPCmode:
                return GetWeightedPriorityTarget();
            case PriorityMode.allMoodsAbove50:
                return GetAllMoodsAbove50Target();
            case PriorityMode.PrioritizeFun:
                return GetFunPriorityTarget();
            case PriorityMode.PrioritizeSleep:
                return GetSleepPriorityTarget();
            case PriorityMode.PrioritizeCleanliness:
                return GetCleanlinessPriorityTarget();
            case PriorityMode.PrioritizeCreativity:
                return GetCreativityPriorityTarget();
            default:
                return GetWeightedPriorityTarget();
        }
    }

    private IInteractable GetWeightedPriorityTarget()
    {
        IInteractable bestTarget = null;
        float bestScore = float.MinValue;

        Debug.Log($"=== Priority Selection Debug ===");
        Debug.Log($"Available objects: {availableObjects.Count}");
        Debug.Log($"Current mode: {currentMode}");

        foreach (IInteractable obj in availableObjects)
        {
            float score = CalculatePriorityScore(obj);
            Debug.Log($"Object: {obj.objectName}, Mood: {obj.moodType}, Score: {score:F2}");
            
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = obj;
            }
        }

        Debug.Log($"Selected: {bestTarget?.objectName} with score: {bestScore:F2}");
        Debug.Log($"=== End Priority Selection ===");

        return bestTarget;
    }

    private float CalculatePriorityScore(IInteractable obj)
    {
        if (npcMoods == null) 
        {
            Debug.LogWarning("NPC_Moods component not found!");
            return 0f;
        }

        float currentMoodValue = GetCurrentMoodValue(obj.moodType);
        float moodDeficit = 100f - currentMoodValue; // How much the mood needs to increase
        float moodWeight = GetMoodWeight(obj.moodType);
        
        // Base score based on mood deficit and priority weight
        float baseScore = moodDeficit * moodWeight;
        
        // Bonus for critical mood levels
        float multiplier = 1.0f;
        if (currentMoodValue <= criticalMoodThreshold)
        {
            multiplier = 2f; // Double the priority for critical moods
        }
        else if (currentMoodValue <= lowMoodThreshold)
        {
            multiplier = 1.5f; // 50% bonus for low moods
        }

        float finalScore = baseScore * multiplier;
        
        Debug.Log($"  {obj.objectName}: Current={currentMoodValue:F1}, Deficit={moodDeficit:F1}, Weight={moodWeight:F1}, BaseScore={baseScore:F1}, Multiplier={multiplier:F1}, Final={finalScore:F1}");
        
        return finalScore;
    }

    private float GetCurrentMoodValue(MoodType moodType)
    {
        if (npcMoods == null)
        {
            Debug.LogWarning("NPC_Moods is null in GetCurrentMoodValue");
            return 50f;
        }
        
        if (npcMoods.moods == null)
        {
            Debug.LogWarning("NPC_Moods.moods array is null");
            return 50f;
        }
        
        int moodIndex = (int)moodType;
        if (moodIndex >= 0 && moodIndex < npcMoods.moods.Length)
        {
            return npcMoods.moods[moodIndex].value;
        }
        
        Debug.LogWarning($"Invalid mood index: {moodIndex} for mood type: {moodType}");
        return 50f;
    }

    private float GetMoodWeight(MoodType moodType)
    {
        switch (moodType)
        {
            case MoodType.Energy:
                return energyWeight;
            case MoodType.Fun:
                return funWeight;
            case MoodType.Creativity:
                return creativityWeight;
            case MoodType.Cleanliness:
                return cleanlinessWeight;
            default:
                return 1f;
        }
    }

    private IInteractable GetAllMoodsAbove50Target()
    {
        // Find objects that can help moods below 50
        var lowMoodObjects = availableObjects.Where(obj => 
            GetCurrentMoodValue(obj.moodType) < 50f).ToList();
        
        if (lowMoodObjects.Count > 0)
        {
            return GetWeightedPriorityTarget(); // Use weighted system for low moods
        }
        
        // If all moods are above 50, pick randomly
        return availableObjects[Random.Range(0, availableObjects.Count)];
    }

    private IInteractable GetFunPriorityTarget()
    {
        return GetPriorityTargetByMood(MoodType.Fun);
    }

    private IInteractable GetSleepPriorityTarget()
    {
        return GetPriorityTargetByMood(MoodType.Energy);
    }

    private IInteractable GetCleanlinessPriorityTarget()
    {
        return GetPriorityTargetByMood(MoodType.Cleanliness);
    }

    private IInteractable GetCreativityPriorityTarget()
    {
        return GetPriorityTargetByMood(MoodType.Creativity);
    }

    private IInteractable GetPriorityTargetByMood(MoodType targetMood)
    {
        var targetObjects = availableObjects.Where(obj => obj.moodType == targetMood).ToList();
        
        if (targetObjects.Count > 0)
        {
            // Return the object that gives the highest mood increase for this type
            return targetObjects.OrderByDescending(obj => obj.moodIncreaseAmount).First();
        }
        
        // If no objects of this mood type, fall back to weighted system
        return GetWeightedPriorityTarget();
    }

    // Public methods to adjust weights
    public void SetEnergyWeight(float weight) => energyWeight = weight;
    public void SetFunWeight(float weight) => funWeight = weight;
    public void SetCreativityWeight(float weight) => creativityWeight = weight;
    public void SetCleanlinessWeight(float weight) => cleanlinessWeight = weight;
}
