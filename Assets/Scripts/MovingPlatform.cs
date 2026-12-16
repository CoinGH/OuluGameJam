using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private Transform[] waypoints;

    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTime = 0.5f;
    [SerializeField] private bool pingPong = true;

    private Rigidbody2D rb;

    private int currentIndex = 0;
    private int direction = 1;
    private bool waiting;
    [SerializeField] private bool needsActivation;
    private bool active;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (waypoints.Length == 0)
        {
            Debug.LogError("No waypoints assigned!");
            enabled = false;
            return;
        }

        transform.position = waypoints[0].position;
    }

    private void FixedUpdate()
    {
        if (!active && needsActivation) return;
        if (waiting)
            return;

        Vector2 target = waypoints[currentIndex].position;

        Vector2 nextPos = Vector2.MoveTowards(
            rb.position,
            target,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPos);

        if (Vector2.Distance(rb.position, target) < 0.05f)
        {
            StartCoroutine(WaitAndAdvance());
        }
    }

    private IEnumerator WaitAndAdvance()
    {
        waiting = true;

        yield return new WaitForSeconds(waitTime);

        currentIndex += direction;

        if (pingPong)
        {
            if (currentIndex >= waypoints.Length)
            {
                direction = -1;
                currentIndex = waypoints.Length - 2;
            }
            else if (currentIndex < 0)
            {
                direction = 1;
                currentIndex = 1;
            }
        }
        else
        {
            if (currentIndex >= waypoints.Length)
                currentIndex = 0;
        }

        waiting = false;
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] && waypoints[i + 1])
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }
    }

    public void Activate()
    {
        active = true;
    }
}