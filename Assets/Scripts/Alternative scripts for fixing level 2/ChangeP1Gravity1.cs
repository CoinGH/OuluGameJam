using System;
using UnityEngine;

public class ChangeP1Gravity1 : MonoBehaviour
{
    public enum TargetGravity { Down, Up }
    
    public TargetGravity targetDirection;
    public bool singleUse;

    private Player1Movement player1;
    private Rigidbody2D player1Rb;

    void Start()
    {
        GameObject p1Object = GameObject.Find("Player1");
        if (p1Object != null)
        {
            player1 = p1Object.GetComponent<Player1Movement>();
            player1Rb = p1Object.GetComponent<Rigidbody2D>();
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipY = (targetDirection == TargetGravity.Up);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || player1Rb == null) return;

        player1Rb.gravityScale = (targetDirection == TargetGravity.Down) ? 1f : -1f;

        if (singleUse)
        {
            Destroy(gameObject);
        }
    }
}