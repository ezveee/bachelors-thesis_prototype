using UnityEngine;

public class Lever : MonoBehaviour
{
    [Header("Links")]
    public Gate connectedGate;

    [Header("Settings")]
    public bool oneShot = true;

    bool triggered;

    public void Activate()
    {
        if (triggered && oneShot) return;
        triggered = true;

        if (connectedGate != null)
            connectedGate.ForceOpen();

        transform.Rotate(0f, 0f, -90f);
    }
}