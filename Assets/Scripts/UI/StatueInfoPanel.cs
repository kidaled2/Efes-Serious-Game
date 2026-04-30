using System.Collections;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class StatueInfoPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;

    [Header("Fade")]
    [SerializeField] private float fadeDuration = 0.2f;

    private Coroutine fadeRoutine;
    private Coroutine autoHideRoutine;

    private void Awake()
    {
        if (panelRoot == null)
        {
            panelRoot = gameObject;
        }

        if (canvasGroup == null)
        {
            canvasGroup = panelRoot.GetComponent<CanvasGroup>();
        }

        SetVisibleImmediate(false);
    }

    public void Show(MousePickupObject pickupObject)
    {
        StatueInfoData info = pickupObject != null ? pickupObject.StatueInfo : null;

        if (info == null)
        {
            Hide();
            return;
        }

        CancelAutoHide();
        SetText(info.DisplayName, info.LongDescription);
        StartFade(1f, false);
    }

    public void ShowMessage(string title, string body, float autoHideDelay = 4f)
    {
        CancelAutoHide();
        SetText(title, body);
        StartFade(1f, false);

        if (autoHideDelay > 0f)
        {
            autoHideRoutine = StartCoroutine(HideAfterDelay(autoHideDelay));
        }
    }

    public void Hide()
    {
        CancelAutoHide();
        StartFade(0f, true);
    }

    private void SetText(string title, string body)
    {
        if (titleText != null)
        {
            titleText.text = title;
        }

        if (bodyText != null)
        {
            bodyText.text = body;
        }
    }

    private void StartFade(float targetAlpha, bool disableAfterFade)
    {
        if (panelRoot == null || canvasGroup == null)
        {
            return;
        }

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        panelRoot.SetActive(true);
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        fadeRoutine = StartCoroutine(FadeTo(targetAlpha, disableAfterFade));
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0.01f, delay));
        autoHideRoutine = null;
        StartFade(0f, true);
    }

    private void CancelAutoHide()
    {
        if (autoHideRoutine != null)
        {
            StopCoroutine(autoHideRoutine);
            autoHideRoutine = null;
        }
    }

    private IEnumerator FadeTo(float targetAlpha, bool disableAfterFade)
    {
        float startAlpha = canvasGroup.alpha;
        float duration = Mathf.Max(0.01f, fadeDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (disableAfterFade)
        {
            panelRoot.SetActive(false);
        }

        fadeRoutine = null;
    }

    private void SetVisibleImmediate(bool visible)
    {
        if (panelRoot == null || canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        panelRoot.SetActive(visible);
    }
}
