using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Monster : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private PlayerSignal signal;
    [SerializeField] private PlayerDeath playerDeath;

    [Header("Movement")]
    [SerializeField] private float huntSpeed = 1.8f;
    [SerializeField] private float wanderSpeed = 0.8f;
    [SerializeField] private float arriveDistance = 1f;
    [SerializeField] private float catchDistance = 1.2f;

    [Header("Torch detection")]
    [SerializeField] private float torchRange = 28f;
    [SerializeField] private float torchIntervalNear = 0.25f;
    [SerializeField] private float torchIntervalFar = 4f;
    [SerializeField] private float torchNoiseNear = 0.5f;
    [SerializeField] private float torchNoiseFar = 6f;
    [SerializeField] private LayerMask sightBlockers = ~0;
    [SerializeField] private float eyeHeight = 1.5f;

    [Header("Radio detection")]
    [SerializeField] private float radioNoise = 0.5f;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 20f;
    [SerializeField] private float wanderPauseMin = 2f;
    [SerializeField] private float wanderPauseMax = 7f;

    [Header("Proximity detection")]
    [SerializeField] private float breathRange = 3f;
    [SerializeField] private float footstepRange = 8f;
    [SerializeField] private float proximityNoise = 1f;

    private NavMeshAgent agent;
    private Vector3 lastKnownPosition;
    private bool hasTarget;
    private float nextTorchCheck;
    private bool isWandering;
    private float pauseUntil;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (playerDeath.IsDead)
        {
            agent.isStopped = true;
            return;
        }

        if (Vector3.Distance(transform.position, signal.Position) <= catchDistance)
        {
            playerDeath.Kill();
            return;
        }

        if (TryGetFix(out Vector3 fix))
        {
            lastKnownPosition = fix;
            hasTarget = true;
            isWandering = false;
        }

        if (hasTarget)
        {
            Hunt();
        }
        else
        {
            Wander();
        }
    }

    private void Hunt()
    {
        agent.speed = huntSpeed;
        agent.SetDestination(lastKnownPosition);

        if (!agent.pathPending && agent.remainingDistance <= arriveDistance)
        {
            hasTarget = false;
            agent.ResetPath();
            pauseUntil = Time.time + Random.Range(wanderPauseMin, wanderPauseMax);
        }
    }

    private void Wander()
    {
        agent.speed = wanderSpeed;

        if (agent.pathPending)
        {
            return;
        }

        if (isWandering)
        {
            if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
            {
                isWandering = false;
                agent.ResetPath();
                pauseUntil = Time.time + Random.Range(wanderPauseMin, wanderPauseMax);
            }
            return;
        }

        if (Time.time < pauseUntil)
        {
            return;
        }

        for (int i = 0; i < 10; i++)
        {
            Vector2 offset = Random.insideUnitCircle * wanderRadius;
            Vector3 candidate = transform.position + new Vector3(offset.x, 0f, offset.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit navHit, 3f, NavMesh.AllAreas))
            {
                agent.SetDestination(navHit.position);
                isWandering = true;
                return;
            }
        }
    }

    private bool TryGetFix(out Vector3 position)
    {
        position = Vector3.zero;
        float distance = Vector3.Distance(transform.position, signal.Position);

        if (distance <= breathRange || (distance <= footstepRange && signal.IsMoving))
        {
            position = AddNoise(signal.Position, proximityNoise);
            return true;
        }

        switch (signal.Current)
        {
            case EmissionType.Radio:
                position = AddNoise(signal.Position, radioNoise);
                return true;
            
            case EmissionType.Torch:
                if (Time.time < nextTorchCheck)
                {
                    return false;
                }

                float t = Mathf.Clamp01(distance / torchRange);
                nextTorchCheck = Time.time + Mathf.Lerp(torchIntervalNear, torchIntervalFar, t);

                if (distance > torchRange || !CanSeePlayer())
                {
                    return false;
                }

                position = AddNoise(signal.Position, Mathf.Lerp(torchNoiseNear, torchNoiseFar, t));
                return true;

            default:
                return false;

        }
    }

    private bool CanSeePlayer()
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = signal.Position + Vector3.up * eyeHeight;
        Vector3 delta = target - eye;

        return !Physics.Raycast(eye, delta.normalized, delta.magnitude, sightBlockers, QueryTriggerInteraction.Ignore);
    }

    private Vector3 AddNoise(Vector3 source, float radius)
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        return new Vector3(source.x + offset.x, source.y, source.z + offset.y);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, torchRange);

        Gizmos.color = new Color(1f, 0.6f, 0f);
        Gizmos.DrawWireSphere(transform.position, footstepRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, breathRange);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, catchDistance);
        
        if (!hasTarget)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, lastKnownPosition);
        Gizmos.DrawWireSphere(lastKnownPosition, 0.5f);
    }

    
}
