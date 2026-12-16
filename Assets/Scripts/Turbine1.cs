using System.Collections.Generic;
using UnityEngine;

public class Turbine1 : MonoBehaviour
{
    public enum BlowDirection { Up, Down, Left, Right }
    public BlowDirection direction = BlowDirection.Right;

    public float strength;
    public bool canBlowBoxes;

    private List<Rigidbody2D> targets = new List<Rigidbody2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null && (other.CompareTag("Player") || other.CompareTag("Box")))
        {
            if (!targets.Contains(rb)) targets.Add(rb);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null && targets.Contains(rb))
        {
            targets.Remove(rb);
        }
    }

    private void FixedUpdate()
    {
        Vector2 dir = Vector2.zero;
        
        switch (direction)
        {
            case BlowDirection.Up: dir = Vector2.up; break;
            case BlowDirection.Down: dir = Vector2.down; break;
            case BlowDirection.Left: dir = Vector2.left; break;
            case BlowDirection.Right: dir = Vector2.right; break;
        }
        
        foreach (Rigidbody2D rb in targets)
        {
            if (rb == null) continue;
            if (rb.CompareTag("Box") && !canBlowBoxes) continue;
            
            rb.AddForce(dir * strength);
        }
    }

    public void AllowBlowingBoxes()
    {
        canBlowBoxes = true;
    }
}