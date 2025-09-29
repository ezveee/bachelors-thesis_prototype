using System;
using UnityEngine;
using UnityEngine.Events;

public class Gate : MonoBehaviour
{
    public Collider2D solid;
    public SpriteRenderer visual;
    public int requiredKeys = 1;
    public bool consumeKeys = true;
    public UnityEvent onOpen;
    public GateInteractor interactor;

    public bool IsOpen => isOpen;
    bool isOpen;

    void Reset()
    {
        if (!solid) solid = GetComponent<Collider2D>();
        if (!visual) visual = GetComponentInChildren<SpriteRenderer>();
    }

    public void TryOpen(PlayerInventory inv)
    {
        if (isOpen) return;
        if (inv != null && inv.HasKey(requiredKeys))
        {
            if (consumeKeys) inv.ConsumeKey(requiredKeys);
            Open();
        }
        else
        {
            Debug.Log("Not enough keys to open. Current amount: " + inv.keys + ", required: " + requiredKeys);
        }
    }

    private void Open()
    {
        isOpen = true;
        if (solid) solid.enabled = false;
        if (visual) visual.enabled = false;
        if (interactor) interactor.enabled = false;
        onOpen?.Invoke();
    }
    
    public void ForceOpen()
    {
        if (isOpen) return;
        Open();
    }
}
