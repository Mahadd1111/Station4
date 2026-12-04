using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Monster : MonoBehaviour
{
    [SerializeField] private PlayerSignal signal;
    [SerializeField] private float arriveDistance = 1f;

    private NavMeshAgent agent;
    private Vector3 lastKnownPosition;
    private bool hasTarget;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (signal.IsEmitting)
        {
            lastKnownPosition = signal.Position;
            hasTarget = true;
        }

        if (!hasTarget)
        {
            if (agent.hasPath)
            {
                agent.ResetPath();
            }
            return;
        }

        agent.SetDestination(lastKnownPosition);

        if (!agent.pathPending && agent.remainingDistance <= arriveDistance)
        {
            hasTarget = false;
            agent.ResetPath();
        }
    }

    private void OnDrawGizmos()
    {
        if (!hasTarget)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, lastKnownPosition);
        Gizmos.DrawWireSphere(lastKnownPosition, 0.5f);
    }
}
