using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var playerSpawn = other.GetComponent<PlayerSpawn>();
        if (playerSpawn == null) return;

        playerSpawn.SetCheckpoint(spawnPoint != null ? spawnPoint.position : transform.position);
    }
}