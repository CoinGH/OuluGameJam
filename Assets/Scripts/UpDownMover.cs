using UnityEngine;

public class UpDownMover : MonoBehaviour
{
    public Transform topPoint;
    public float speed = 2f;

    private Vector3 startPos;
    private bool movingUp = true;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (movingUp)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                topPoint.position,
                speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, topPoint.position) < 0.01f)
            {
                movingUp = false;
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPos,
                speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, startPos) < 0.01f)
            {
                movingUp = true;
            }
        }
    }
}
