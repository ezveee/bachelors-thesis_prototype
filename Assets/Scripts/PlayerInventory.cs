using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int keys;
    public bool hasDash;
    public int deathCounter;
    
    public bool HasKey(int amount = 1) => keys >= amount;

    public void AddKey(int amount = 1)
    {
        keys += amount;
        OnChanged?.Invoke();
    }

    public bool ConsumeKey(int amount = 1)
    {
        if (keys < amount) return false;
        keys -= amount;
        OnChanged?.Invoke();
        return true;
    }
    
    public void UnlockDash()
    {
        if (hasDash) return;
        hasDash = true;
        OnChanged?.Invoke();
    }
    
    public void IncreaseDeathCounter()
    {
        ++deathCounter;
        OnChanged?.Invoke();
    }

    public event System.Action OnChanged;
}
