using System;
using TMPro;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private Dialogue[] dialogue;
    public bool singleUse;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        DialogueManager.Instance.displayDialogue(dialogue);
        if (singleUse)
            Destroy(gameObject);
    }
}
