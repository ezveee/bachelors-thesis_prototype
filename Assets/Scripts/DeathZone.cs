using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player")) return;
        c.GetComponent<PlayerInventory>()?.IncreaseDeathCounter();
        c.GetComponent<PlayerSpawn>()?.Respawn();
    }
}
