using System;
using UnityEngine;

public class Turbine : MonoBehaviour
{
    public float strength;
    public GameObject player;
    private bool inside;
    public bool leftToRight;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player = other.gameObject;
        inside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        inside = false;
        player = null;
    }

    private void FixedUpdate()
    {
        if (!player) return;
        if (leftToRight)
            player.GetComponent<Rigidbody2D>().AddForce(Vector2.right * strength);
        else if (!leftToRight)
            player.GetComponent<Rigidbody2D>().AddForce(Vector2.up * strength);
    }
}
