using System;
using UnityEngine;

public class ChangeP1Gravity : MonoBehaviour
{
    private Player1Movement player1;
    public bool singleUse;
    void Start()
    {
        player1 = GameObject.Find("Player1").GetComponent<Player1Movement>();
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        float gravity = player1.GetComponent<Rigidbody2D>().gravityScale == 1 ? -1 : 1;
        player1.GetComponent<Rigidbody2D>().gravityScale = gravity;
        if (singleUse)
        {
            Destroy(gameObject);
        }
        if (gameObject.GetComponent<SpriteRenderer>().flipY == true)
            gameObject.GetComponent<SpriteRenderer>().flipY = false;
        else 
            gameObject.GetComponent<SpriteRenderer>().flipY = true;
    }
}
