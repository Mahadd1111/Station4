using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private PlayerSignal signal;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float arriveDistance = 0.5f;

    private Vector3 lastKnownPosition;
    private bool hasTarget;

    private void Update()
    {
        if (signal.IsEmitting)
        {
            lastKnownPosition = signal.Position;
            hasTarget = true;
        }

        if (!hasTarget)
        {
            return;
        }

        Vector3 target = new(lastKnownPosition.x, transform.position.y, lastKnownPosition.z);
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, target) <= arriveDistance)
        {
            hasTarget = false;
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
