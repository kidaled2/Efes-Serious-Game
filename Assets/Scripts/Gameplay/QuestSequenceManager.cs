using UnityEngine;

[DisallowMultipleComponent]
public class QuestSequenceManager : MonoBehaviour
{
    public const string ArchaeologyQuestKey = "archaeology";
    public const string StatueQuestKey = "statue";
    public const string FinalButtonQuestKey = "final_button";

    private const string ArchaeologyQuestText = "Arkeolojik kazı alanlarındaki eserleri çıkar ve doğru saklama alanlarına yerleştir";
    private const string StatueQuestText = "Celsus Kütüphanesi önündeki heykelleri doğru kaidelere yerleştir";
    private const string FinalButtonQuestText = "Celsus Kütüphanesi içinde butona basarak oyunu bitir";

    [Header("Managers")]
    [SerializeField] private ArchaeologicalPlacementPuzzleManager archaeologyManager;
    [SerializeField] private StatuePlacementPuzzleManager statueManager;
    [SerializeField] private QuestListUI questListUI;

    [Header("Stage Objects")]
    [SerializeField] private GameObject statueSnapZonesRoot;
    [SerializeField] private GameObject[] statueObjects;
    [SerializeField] private GameObject endGameButtonRoot;

    private bool archaeologyCompleted;
    private bool statueCompleted;
    private bool finalButtonCompleted;

    private void Awake()
    {
        if (archaeologyManager == null)
        {
            archaeologyManager = FindObjectOfType<ArchaeologicalPlacementPuzzleManager>(true);
        }

        if (statueManager == null)
        {
            statueManager = FindObjectOfType<StatuePlacementPuzzleManager>(true);
        }

        if (questListUI == null)
        {
            questListUI = FindObjectOfType<QuestListUI>(true);
        }

        Subscribe();
        ApplyInitialState();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (archaeologyManager != null)
        {
            archaeologyManager.ProgressChanged += HandleArchaeologyProgressChanged;
            archaeologyManager.Completed += HandleArchaeologyCompleted;
        }

        if (statueManager != null)
        {
            statueManager.ProgressChanged += HandleStatueProgressChanged;
            statueManager.Completed += HandleStatueCompleted;
        }

        WorldEndGameButton endButton = endGameButtonRoot != null
            ? endGameButtonRoot.GetComponent<WorldEndGameButton>()
            : null;

        if (endButton != null)
        {
            endButton.Pressed += HandleFinalButtonPressed;
        }
    }

    private void Unsubscribe()
    {
        if (archaeologyManager != null)
        {
            archaeologyManager.ProgressChanged -= HandleArchaeologyProgressChanged;
            archaeologyManager.Completed -= HandleArchaeologyCompleted;
        }

        if (statueManager != null)
        {
            statueManager.ProgressChanged -= HandleStatueProgressChanged;
            statueManager.Completed -= HandleStatueCompleted;
        }

        WorldEndGameButton endButton = endGameButtonRoot != null
            ? endGameButtonRoot.GetComponent<WorldEndGameButton>()
            : null;

        if (endButton != null)
        {
            endButton.Pressed -= HandleFinalButtonPressed;
        }
    }

    private void ApplyInitialState()
    {
        archaeologyCompleted = archaeologyManager != null && archaeologyManager.IsCompleted;
        statueCompleted = statueManager != null && statueManager.IsCompleted;

        SetStatueStageActive(archaeologyCompleted);
        SetFinalButtonActive(statueCompleted);
        RefreshQuestUI();
    }

    private void HandleArchaeologyProgressChanged(int completedCount, int totalCount)
    {
        if (!archaeologyCompleted)
        {
            questListUI?.SetActiveQuestProgress(completedCount, totalCount);
        }
    }

    private void HandleArchaeologyCompleted()
    {
        archaeologyCompleted = true;
        SetStatueStageActive(true);
        RefreshQuestUI();
    }

    private void HandleStatueProgressChanged(int completedCount, int totalCount)
    {
        if (archaeologyCompleted && !statueCompleted)
        {
            questListUI?.SetActiveQuestProgress(completedCount, totalCount);
        }
    }

    private void HandleStatueCompleted()
    {
        statueCompleted = true;
        SetFinalButtonActive(true);
        RefreshQuestUI();
    }

    private void HandleFinalButtonPressed()
    {
        finalButtonCompleted = true;
        RefreshQuestUI();
    }

    private void SetStatueStageActive(bool isActive)
    {
        if (statueManager != null)
        {
            statueManager.enabled = isActive;
        }

        if (statueSnapZonesRoot != null)
        {
            statueSnapZonesRoot.SetActive(isActive);
        }

        if (statueObjects == null)
        {
            return;
        }

        for (int i = 0; i < statueObjects.Length; i++)
        {
            if (statueObjects[i] != null)
            {
                statueObjects[i].SetActive(isActive);
            }
        }
    }

    private void SetFinalButtonActive(bool isActive)
    {
        if (endGameButtonRoot != null)
        {
            endGameButtonRoot.SetActive(isActive);
        }
    }

    private void RefreshQuestUI()
    {
        if (questListUI == null)
        {
            return;
        }

        if (!archaeologyCompleted)
        {
            int completed = archaeologyManager != null ? archaeologyManager.CompletedCount : 0;
            int total = archaeologyManager != null ? archaeologyManager.TotalPlacements : 0;
            questListUI.SetActiveQuest(ArchaeologyQuestKey, ArchaeologyQuestText, completed, total, true);
            questListUI.SetCompletedQuests();
            return;
        }

        if (!statueCompleted)
        {
            int completed = statueManager != null ? statueManager.CompletedCount : 0;
            int total = statueManager != null ? statueManager.TotalPlacements : 0;
            questListUI.SetActiveQuest(StatueQuestKey, StatueQuestText, completed, total, true);
            questListUI.SetCompletedQuests(ArchaeologyQuestText);
            return;
        }

        if (!finalButtonCompleted)
        {
            questListUI.SetActiveQuest(FinalButtonQuestKey, FinalButtonQuestText, 0, 0, false);
            questListUI.SetCompletedQuests(ArchaeologyQuestText, StatueQuestText);
            return;
        }

        questListUI.SetActiveQuest(FinalButtonQuestKey, "Tüm görevler tamamlandı.", 0, 0, false);
        questListUI.SetCompletedQuests(ArchaeologyQuestText, StatueQuestText, FinalButtonQuestText);
    }
}
