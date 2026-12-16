using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PickupTriangle1 : MonoBehaviour
{
    public string sceneName;
    
    private HashSet<Collider2D> playersInZone = new HashSet<Collider2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }
        
        playersInZone.Add(other); 

        if (playersInZone.Count >= 2)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playersInZone.Remove(other);
        }
    }
}