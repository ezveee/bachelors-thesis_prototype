using UnityEngine;
using TMPro;
using System.Collections;

public class PromptUI : MonoBehaviour
{
    public static PromptUI I;
    [SerializeField] CanvasGroup group;
    [SerializeField] TextMeshProUGUI label;

    Coroutine hideRoutine;

    void Awake() => I = this;

    public void Show(string msg, float autoHideSeconds = 0f)
    {
        if (!group || !label) return;

        label.text = msg;
        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.interactable = false;

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        if (autoHideSeconds > 0f)
            hideRoutine = StartCoroutine(HideAfterDelay(autoHideSeconds));
    }

    public void Hide()
    {
        if (!group) return;
        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        group.alpha = 0f;
    }

    IEnumerator HideAfterDelay(float sec)
    {
        yield return new WaitForSeconds(sec);
        Hide();
    }
}