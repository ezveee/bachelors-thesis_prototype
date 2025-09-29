using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GateInteractor : MonoBehaviour
{
    public Gate gate;

    void Awake()
    {
        if (gate != null)
        {
            gate.onOpen.AddListener(HandleGateOpened);
        }
    }

    void OnDestroy()
    {
        if (gate != null)
        {
            gate.onOpen.RemoveListener(HandleGateOpened);
        }
    }

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gate || gate.IsOpen) return;
        if (!other.CompareTag("Player")) return;

        var inv = other.GetComponent<PlayerInventory>();
        int need = Mathf.Max(0, gate.requiredKeys - (inv ? inv.keys : 0));
        string txt = need <= 0
            ? "Press E to open the gate"
            : $"Need {gate.requiredKeys} key(s). You have {inv?.keys ?? 0}.";
        PromptUI.I?.Show(txt);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!gate || gate.IsOpen) return;
        if (!other.CompareTag("Player") || !Input.GetKeyDown(KeyCode.E)) return;

        var inv = other.GetComponent<PlayerInventory>();
        gate.TryOpen(inv);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PromptUI.I?.Hide();
    }

    void HandleGateOpened()
    {
        PromptUI.I?.Hide();
        gameObject.SetActive(false);
    }
}