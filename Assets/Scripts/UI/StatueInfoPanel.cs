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

        if (titleText != null)
        {
            titleText.text = info.DisplayName;
        }

        if (bodyText != null)
        {
            bodyText.text = info.LongDescription;
        }

        StartFade(1f, false);
    }

    public void Hide()
    {
        StartFade(0f, true);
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
