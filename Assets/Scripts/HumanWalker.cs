using UnityEngine;

public class HumanWalker : MonoBehaviour
{
    public WaypointPath path;
    public Transform houseDoor;   // 👈 assign house

    public float walkSpeed = 2f;
    public float rotationSpeed = 5f;

    private int index = 0;
    private Animator animator;

    private bool goingHome = false;
    private float waitTime = 5f;
    private float timer = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        FindClosestWaypoint();
    }

    void Update()
    {
        if (goingHome)
        {
            GoToHouse();
        }
        else
        {
            WalkPath();
        }
    }

    void WalkPath()
    {
        if (path == null || path.waypoints.Length == 0) return;

        Transform target = path.waypoints[index];

        MoveTo(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.5f)
        {
            index++;
            if (index >= path.waypoints.Length)
                index = 0;
        }

        // Randomly decide to go home
        if (Random.value < 0.001f)
        {
            goingHome = true;
        }
    }

    void GoToHouse()
    {
        if (houseDoor == null) return;

        MoveTo(houseDoor.position);

        if (Vector3.Distance(transform.position, houseDoor.position) < 0.5f)
        {
            timer += Time.deltaTime;

            if (timer >= waitTime)
            {
                timer = 0;
                goingHome = false;
                FindClosestWaypoint();
            }
        }
    }

    void MoveTo(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;

        transform.position += direction * walkSpeed * Time.deltaTime;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }

        if (animator != null)
        {
            float speed = new Vector3(direction.x, 0, direction.z).magnitude;
            animator.SetFloat("Speed", speed);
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