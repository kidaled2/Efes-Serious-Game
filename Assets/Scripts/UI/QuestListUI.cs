using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class QuestListUI : MonoBehaviour
{
    [Header("Quest Sections")]
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private Image panelBackground;
    [SerializeField] private TMP_Text activeQuestHeaderText;
    [SerializeField] private TMP_Text activeQuestDescriptionText;
    [SerializeField] private TMP_Text activeQuestProgressText;
    [SerializeField] private GameObject completedSectionRoot;
    [SerializeField] private TMP_Text completedQuestsHeaderText;
    [SerializeField] private TMP_Text completedQuestsText;

    [Header("Completed Toggle")]
    [SerializeField] private KeyCode completedToggleKey = KeyCode.Tab;
    [SerializeField] private Vector2 compactPanelSize = new Vector2(420f, 130f);
    [SerializeField] private Vector2 expandedPanelSize = new Vector2(420f, 255f);

    [Header("Colors")]
    [SerializeField] private Color panelColor = new Color(0.025f, 0.032f, 0.03f, 0.78f);
    [SerializeField] private Color activeHeaderColor = new Color(0.494f, 0.878f, 0.541f, 1f);
    [SerializeField] private Color activeDescriptionColor = new Color(0.93f, 0.96f, 0.92f, 1f);
    [SerializeField] private Color activeProgressColor = new Color(0.56f, 0.9f, 0.82f, 1f);
    [SerializeField] private Color completedHeaderColor = new Color(0.76f, 0.82f, 0.78f, 1f);
    [SerializeField] private Color completedTextColor = new Color(0.86f, 0.9f, 0.86f, 1f);

    [Header("Legacy Progress")]
    [SerializeField] private TMP_Text statuePlacementText;
    [SerializeField] private string statuePlacementFormat = "Yerleştirilen Heykeller: {0}/{1}";
    [SerializeField] private TMP_Text archaeologyPlacementText;
    [SerializeField] private string archaeologyPlacementFormat = "Sınıflandırılan Eserler: {0}/{1}";

    private string activeQuestKey = string.Empty;
    private string completedQuestList = string.Empty;
    private bool completedSectionVisible;

    private void Awake()
    {
        if (panelRect == null)
        {
            panelRect = GetComponent<RectTransform>();
        }

        if (panelBackground == null)
        {
            panelBackground = GetComponent<Image>();
        }

        ApplyVisualStyle();

        if (activeQuestHeaderText != null)
        {
            activeQuestHeaderText.text = "Aktif Görev";
        }

        if (completedQuestsHeaderText != null)
        {
            completedQuestsHeaderText.text = "Tamamlanmış Görevler";
        }

        RefreshCompletedText();
        SetCompletedSectionVisible(false, force: true);
    }

    private void Update()
    {
        SetCompletedSectionVisible(Input.GetKey(completedToggleKey));
    }

    public void SetActiveQuest(string questKey, string description, int completedCount, int totalCount, bool showProgress)
    {
        activeQuestKey = questKey ?? string.Empty;

        if (activeQuestDescriptionText != null)
        {
            activeQuestDescriptionText.text = description;
        }

        SetActiveQuestProgress(completedCount, totalCount, showProgress);
    }

    public void SetActiveQuestProgress(int completedCount, int totalCount, bool showProgress = true)
    {
        if (activeQuestProgressText == null)
        {
            return;
        }

        activeQuestProgressText.text = showProgress
            ? $"İlerleme: {Mathf.Max(0, completedCount)}/{Mathf.Max(0, totalCount)}"
            : string.Empty;
    }

    public void SetCompletedQuests(params string[] completedQuests)
    {
        completedQuestList = string.Empty;

        if (completedQuests != null)
        {
            for (int i = 0; i < completedQuests.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(completedQuests[i]))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(completedQuestList))
                {
                    completedQuestList += "\n";
                }

                completedQuestList += $"- {completedQuests[i]}";
            }
        }

        RefreshCompletedText();
    }

    public void SetStatuePlacementProgress(int completedCount, int totalCount)
    {
        if (activeQuestKey == QuestSequenceManager.StatueQuestKey)
        {
            SetActiveQuestProgress(completedCount, totalCount);
        }

        if (statuePlacementText == null)
        {
            return;
        }

        statuePlacementText.text = string.Format(
            statuePlacementFormat,
            Mathf.Max(0, completedCount),
            Mathf.Max(0, totalCount));
    }

    public void SetArchaeologyPlacementProgress(int completedCount, int totalCount)
    {
        if (activeQuestKey == QuestSequenceManager.ArchaeologyQuestKey)
        {
            SetActiveQuestProgress(completedCount, totalCount);
        }

        if (archaeologyPlacementText == null)
        {
            return;
        }

        archaeologyPlacementText.text = string.Format(
            archaeologyPlacementFormat,
            Mathf.Max(0, completedCount),
            Mathf.Max(0, totalCount));
    }

    private void RefreshCompletedText()
    {
        if (completedQuestsText != null)
        {
            completedQuestsText.text = string.IsNullOrEmpty(completedQuestList)
                ? "Henüz tamamlanan görev yok."
                : completedQuestList;
        }
    }

    private void ApplyVisualStyle()
    {
        if (panelBackground != null)
        {
            panelBackground.color = panelColor;
        }

        if (activeQuestHeaderText != null)
        {
            activeQuestHeaderText.color = activeHeaderColor;
        }

        if (activeQuestDescriptionText != null)
        {
            activeQuestDescriptionText.color = activeDescriptionColor;
        }

        if (activeQuestProgressText != null)
        {
            activeQuestProgressText.color = activeProgressColor;
        }

        if (completedQuestsHeaderText != null)
        {
            completedQuestsHeaderText.color = completedHeaderColor;
        }

        if (completedQuestsText != null)
        {
            completedQuestsText.color = completedTextColor;
        }
    }

    private void SetCompletedSectionVisible(bool visible, bool force = false)
    {
        if (!force && completedSectionVisible == visible)
        {
            return;
        }

        completedSectionVisible = visible;

        if (completedSectionRoot != null)
        {
            completedSectionRoot.SetActive(visible);
        }

        if (panelRect != null)
        {
            panelRect.sizeDelta = visible ? expandedPanelSize : compactPanelSize;
        }
    }
}
