using UnityEngine;

public class RoomExit : MonoBehaviour
{
    [SerializeField] private string exitReason = "room_end";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var logger = FindObjectOfType<AttemptLogger>();
        logger?.EndAttempt(exitReason);
    }
}