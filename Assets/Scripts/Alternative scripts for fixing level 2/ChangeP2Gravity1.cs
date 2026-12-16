using System;
using UnityEngine;

public class ChangeP2Gravity1 : MonoBehaviour
{
    public enum TargetGravity { Down, Up }

    public TargetGravity targetDirection;
    public bool singleUse;

    private Player2Movement player2;
    private Rigidbody2D player2Rb;

    void Start()
    {
        GameObject p2Object = GameObject.Find("Player2");
        if (p2Object != null)
        {
            player2 = p2Object.GetComponent<Player2Movement>();
            player2Rb = p2Object.GetComponent<Rigidbody2D>();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || player2Rb == null) return;

        player2Rb.gravityScale = (targetDirection == TargetGravity.Down) ? 1f : -1f;

        if (singleUse)
        {
            Destroy(gameObject);
        }
    }
}