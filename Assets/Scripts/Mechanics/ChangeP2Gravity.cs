using System;
using UnityEngine;

public class ChangeP2Gravity : MonoBehaviour
{
    private Player2Movement player2;
    public bool singleUse;
    void Start()
    {
        player2 = GameObject.Find("Player2").GetComponent<Player2Movement>();
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        float gravity = player2.GetComponent<Rigidbody2D>().gravityScale == 1 ? -1 : 1;
        player2.GetComponent<Rigidbody2D>().gravityScale = gravity;
        if (singleUse)
        {
            Destroy(gameObject);
        }
    }
}