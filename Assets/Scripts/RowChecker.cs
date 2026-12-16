using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D))]
public class RowChecker : MonoBehaviour
{
    public int requiredBoxes = 4;
    public UnityEvent onRowComplete;
    private int currentBoxes = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Box"))
        {
            currentBoxes++;
            if (currentBoxes >= requiredBoxes)
            {
                onRowComplete.Invoke();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Box"))
        {
            currentBoxes--;
        }
    }
}