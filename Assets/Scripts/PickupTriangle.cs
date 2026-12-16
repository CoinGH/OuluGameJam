using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PickupTriangle : MonoBehaviour
{
    public string sceneName;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Entered!");
        if (!other.CompareTag("Player"))
        {
            return;
        }
        SceneManager.LoadScene(sceneName);
        Debug.Log("Victory");
    }

}
