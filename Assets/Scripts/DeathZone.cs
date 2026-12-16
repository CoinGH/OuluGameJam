using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance?.Respawn();
        DeathCounter DC = GameObject.Find("DeathCounter").GetComponent<DeathCounter>();
        DC.OnDeath(other.gameObject);
    }
}
