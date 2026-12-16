using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D))]
public class BasicButton : MonoBehaviour
{
    [SerializeField] private bool SingleUse = false;
    public UnityEvent onEnter;
    public Sprite pressedButton;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;
        onEnter.Invoke();
        SpriteRenderer SP = gameObject.GetComponent<SpriteRenderer>();
        SP.sprite = pressedButton;
        if (SingleUse)
        {
            Destroy(gameObject);
        }
    }
}
