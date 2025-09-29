using UnityEngine;

public class RoomEntrance : MonoBehaviour
{
    [SerializeField] private string roomId;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var logger = FindObjectOfType<AttemptLogger>();
        if (logger is null) return;

        logger.EndAttempt("exit_to_" + roomId);
        logger.SetRoom(roomId);
        logger.BeginAttempt("enter_" + roomId);
    }
}
