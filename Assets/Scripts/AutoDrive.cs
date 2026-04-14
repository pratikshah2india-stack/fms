using UnityEngine;

public class AutoDrive : MonoBehaviour
{
    public WaypointPath path;
    public float speed = 6f;
    public float rotationSpeed = 5f;

    private int index = 0;

    void Start()
    {
        FindClosestWaypoint();
    }

    void Update()
    {
        if (path == null || path.waypoints.Length == 0) return;

        Transform target = path.waypoints[index];

        Vector3 direction = (target.position - transform.position).normalized;

        transform.position += direction * speed * Time.deltaTime;

        // Smooth rotation
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }

        // Move to next waypoint
        if (Vector3.Distance(transform.position, target.position) < 1f)
        {
            index++;

            if (index >= path.waypoints.Length)
                index = 0;
        }
    }

    void FindClosestWaypoint()
    {
        float shortestDistance = Mathf.Infinity;

        for (int i = 0; i < path.waypoints.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, path.waypoints[i].position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                index = i;
            }
        }
    }
}