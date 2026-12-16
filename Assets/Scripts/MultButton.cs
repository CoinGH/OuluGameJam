using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class MultButton : MonoBehaviour
{
    private bool canUse;
    public UnityEvent onUse;
    private InputAction interact;
    private void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        interact = GameManager.Instance.controls.FindAction("Interact");
        canUse = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        canUse = false;
    }

    private void Update()
    {
        if (!canUse) return;
        if (interact.WasPressedThisFrame())
        {
            onUse.Invoke();
        }
    }
}
