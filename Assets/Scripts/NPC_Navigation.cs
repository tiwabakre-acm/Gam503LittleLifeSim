using UnityEngine;
using UnityEngine.AI;

public class NPC_Navigation : MonoBehaviour
{
    [Header("Wandering Settings")]
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private float movementSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private float stoppingDistance = 0.5f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    [SerializeField] private Color gizmoColor = Color.yellow;
    
    private NavMeshAgent agent;
    private Vector3 currentDestination;
    private bool isWandering = false;
    private float waitTimer = 0f;
    private float currentWaitTime = 0f;
    private bool isControlledByBrain = false;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }
        
        ConfigureAgent();
        
        NPC_Brain brain = GetComponent<NPC_Brain>();
        if (brain != null)
        {
            isControlledByBrain = true;
        }
        else
        {
            StartWandering();
        }
    }
    
    void Update()
    {
        if (!isControlledByBrain && isWandering)
        {
            HandleWandering();
        }
    }
    
    private void ConfigureAgent()
    {
        agent.speed = movementSpeed;
        agent.angularSpeed = rotationSpeed;
        agent.stoppingDistance = stoppingDistance;
        agent.updateRotation = true;
        agent.updateUpAxis = false;
    }
    
    private void StartWandering()
    {
        isWandering = true;
        SetNewRandomDestination();
    }
    
    private void HandleWandering()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (waitTimer <= 0f)
            {
                currentWaitTime = Random.Range(minWaitTime, maxWaitTime);
                waitTimer = currentWaitTime;
            }
            
            waitTimer -= Time.deltaTime;
            
            if (waitTimer <= 0f)
            {
                SetNewRandomDestination();
            }
        }
    }
    
    private void SetNewRandomDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1))
        {
            currentDestination = hit.position;
            agent.SetDestination(currentDestination);
        }
        else
        {
            SetNewRandomDestination();
        }
    }
    
    public void SetWanderRadius(float radius)
    {
        wanderRadius = radius;
    }
    
    public void SetMovementSpeed(float speed)
    {
        movementSpeed = speed;
        if (agent != null)
        {
            agent.speed = speed;
        }
    }
    
    public void PauseWandering()
    {
        isWandering = false;
        if (agent != null)
        {
            agent.isStopped = true;
        }
    }
    
    public void ResumeWandering()
    {
        if (!isControlledByBrain)
        {
            isWandering = true;
            if (agent != null)
            {
                agent.isStopped = false;
            }
        }
    }
    
    public void SetDestination(Vector3 destination)
    {
        currentDestination = destination;
        agent.SetDestination(destination);
        
        if (agent.isStopped)
        {
            agent.isStopped = false;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        
        Gizmos.color = gizmoColor;
        
        Gizmos.DrawWireSphere(transform.position, wanderRadius);
        
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(currentDestination, 0.5f);
            
            Gizmos.color = Color.green;
            Vector3[] path = agent.path.corners;
            for (int i = 0; i < path.Length - 1; i++)
            {
                Gizmos.DrawLine(path[i], path[i + 1]);
            }
        }
    }
}
