using TMPro;
using UnityEngine;

public class DeathCounterUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TMP_Text label;

    private void Awake()
    {
        if (!inventory) inventory = FindObjectOfType<PlayerInventory>();
        if (!label) label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        if (inventory == null || label == null) return;
        label.text = inventory.deathCounter.ToString();
    }
}