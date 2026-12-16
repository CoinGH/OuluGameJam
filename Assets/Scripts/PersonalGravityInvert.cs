using System;
using UnityEngine;

public class PersonalGravityInvert : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<Rigidbody2D>().gravityScale == 1)
                other.GetComponent<Rigidbody2D>().gravityScale = -1;
            else if (other.GetComponent<Rigidbody2D>().gravityScale == -1)
                other.GetComponent<Rigidbody2D>().gravityScale = 1;
        }
            
    }
}
