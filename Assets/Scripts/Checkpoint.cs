using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform player1Spawn;
    public Transform player2Spawn;

    public Vector2 gravity;
    public float player1GravityScale = 1f;
    public float player2GravityScale = -1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        gravity = Physics2D.gravity;

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.player1 != null)
            {
                var rb1 = GameManager.Instance.player1.GetComponent<Rigidbody2D>();
                if (rb1 != null)
                {
                    player1GravityScale = rb1.gravityScale;
                }
            }

            if (GameManager.Instance.player2 != null)
            {
                var rb2 = GameManager.Instance.player2.GetComponent<Rigidbody2D>();
                if (rb2 != null)
                {
                    player2GravityScale = rb2.gravityScale;
                }
            }

            GameManager.Instance.SetCheckpoint(this);
        }
    }
}
