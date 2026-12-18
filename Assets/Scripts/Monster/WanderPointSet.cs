using UnityEngine;

public class WanderPointSet : MonoBehaviour
{
    private Transform[] points;

    private void Awake()
    {
        points = new Transform[transform.childCount];

        for (int i = 0; i< transform.childCount; i++)
        {
            points[i] = transform.GetChild(i);
        }
    }

    public Vector3 GetRandomPoint(Vector3 awayFrom, float minDistance)
    {
        if (points.Length == 0)
        {
            return awayFrom;
        }

        for (int i=0; i < 10; i++)
        {
            Transform candidate = points[Random.Range(0, points.Length)];

            if (Vector3.Distance(candidate.position, awayFrom) >= minDistance)
            {
                return candidate.position;
            }
        }

        return points[Random.Range(0,points.Length)].position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;

        foreach (Transform child in transform)
        {
            Gizmos.DrawWireSphere(child.position, 0.6f);
        }
    }
}
