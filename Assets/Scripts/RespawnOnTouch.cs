using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RespawnOnTouch : MonoBehaviour
{
    void Reset() { GetComponent<Collider2D>().isTrigger = true; }
    void OnTriggerEnter2D(Collider2D other)
    {
        var spawn = other.GetComponentInParent<PlayerSpawn>();
        if (spawn != null)
        {
            other.GetComponent<PlayerInventory>()?.IncreaseDeathCounter();
            spawn.Respawn();
        }
    }
}
