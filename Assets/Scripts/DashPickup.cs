using UnityEngine;

public class DashPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var inv = other.GetComponentInParent<PlayerInventory>();
        if (inv is null) return;
        inv.UnlockDash();
        PromptUI.I?.Show("Dash unlocked! Press Shift (or Fire3) to dash.", 7f);
        Destroy(gameObject);
        Debug.Log("Dash Pickup; Inv hasDash: " + inv.hasDash);
    }
}