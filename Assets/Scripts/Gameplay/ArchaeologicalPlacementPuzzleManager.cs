using System;
using UnityEngine;

[DisallowMultipleComponent]
public class ArchaeologicalPlacementPuzzleManager : MonoBehaviour
{
    public event Action<int, int> ProgressChanged;
    public event Action Completed;

    [Serializable]
    private class ArtifactPlacement
    {
        [SerializeField] private MouseSnapZone snapZone;
        [SerializeField] private MousePickupObject expectedObject;
        [SerializeField] private string correctTitle = "Doğru sınıflandırma.";
        [TextArea(2, 5)]
        [SerializeField] private string correctMessage;
        [SerializeField] private string wrongTitle = "Bu seçim uygun değil.";
        [TextArea(2, 5)]
        [SerializeField] private string wrongMessage;

        public MouseSnapZone SnapZone => snapZone;
        public MousePickupObject ExpectedObject => expectedObject;
        public string CorrectTitle => correctTitle;
        public string CorrectMessage => correctMessage;
        public string WrongTitle => wrongTitle;
        public string WrongMessage => wrongMessage;

        public bool IsCorrectlyPlaced => snapZone != null
            && expectedObject != null
            && snapZone.SnappedObject == expectedObject;
    }

    [Header("Placements")]
    [SerializeField] private ArtifactPlacement[] placements = Array.Empty<ArtifactPlacement>();

    [Header("UI")]
    [SerializeField] private StatueInfoPanel feedbackPanel;
    [SerializeField] private QuestListUI questListUI;
    [SerializeField] private float feedbackDisplaySeconds = 5f;

    private MousePickupObject[] lastSnappedObjects = Array.Empty<MousePickupObject>();
    private int lastCompletedCount = -1;
    private bool puzzleCompleted;

    public int TotalPlacements => placements != null ? placements.Length : 0;
    public int CompletedCount => CountCorrectPlacements();
    public bool IsCompleted => puzzleCompleted || (TotalPlacements > 0 && CompletedCount >= TotalPlacements);

    private void Start()
    {
        CacheInitialSnappedObjects();
        UpdateProgress(forceUpdate: true);
    }

    private void Update()
    {
        UpdateSnappedObjectFeedback();
        UpdateProgress(forceUpdate: false);
    }

    private void CacheInitialSnappedObjects()
    {
        int count = TotalPlacements;
        lastSnappedObjects = new MousePickupObject[count];

        for (int i = 0; i < count; i++)
        {
            MouseSnapZone snapZone = placements[i] != null ? placements[i].SnapZone : null;
            lastSnappedObjects[i] = snapZone != null ? snapZone.SnappedObject : null;
        }
    }

    private void UpdateSnappedObjectFeedback()
    {
        int count = TotalPlacements;

        if (lastSnappedObjects == null || lastSnappedObjects.Length != count)
        {
            CacheInitialSnappedObjects();
        }

        for (int i = 0; i < count; i++)
        {
            ArtifactPlacement zonePlacement = placements[i];
            MouseSnapZone snapZone = zonePlacement != null ? zonePlacement.SnapZone : null;
            MousePickupObject snappedObject = snapZone != null ? snapZone.SnappedObject : null;

            if (lastSnappedObjects[i] == snappedObject)
            {
                continue;
            }

            lastSnappedObjects[i] = snappedObject;

            if (snappedObject != null)
            {
                ShowFeedback(zonePlacement, snappedObject);
            }
        }
    }

    private void ShowFeedback(ArtifactPlacement zonePlacement, MousePickupObject snappedObject)
    {
        if (feedbackPanel == null)
        {
            return;
        }

        ArtifactPlacement artifactPlacement = FindPlacementForObject(snappedObject);

        if (artifactPlacement == null)
        {
            feedbackPanel.ShowMessage(
                "Bu seçim uygun değil.",
                "Bu eser bu sınıflandırma alanına ait değil.",
                feedbackDisplaySeconds);
            return;
        }

        bool isCorrect = zonePlacement == artifactPlacement;
        string title = isCorrect ? artifactPlacement.CorrectTitle : artifactPlacement.WrongTitle;
        string message = isCorrect ? artifactPlacement.CorrectMessage : artifactPlacement.WrongMessage;

        feedbackPanel.ShowMessage(title, message, feedbackDisplaySeconds);
    }

    private ArtifactPlacement FindPlacementForObject(MousePickupObject pickupObject)
    {
        if (pickupObject == null || placements == null)
        {
            return null;
        }

        for (int i = 0; i < placements.Length; i++)
        {
            ArtifactPlacement placement = placements[i];

            if (placement != null && placement.ExpectedObject == pickupObject)
            {
                return placement;
            }
        }

        return null;
    }

    private void UpdateProgress(bool forceUpdate)
    {
        int completedCount = CountCorrectPlacements();
        int totalPlacements = TotalPlacements;

        if (forceUpdate || completedCount != lastCompletedCount)
        {
            questListUI?.SetArchaeologyPlacementProgress(completedCount, totalPlacements);
            ProgressChanged?.Invoke(completedCount, totalPlacements);
            lastCompletedCount = completedCount;
        }

        if (!puzzleCompleted && totalPlacements > 0 && completedCount >= totalPlacements)
        {
            puzzleCompleted = true;
            Completed?.Invoke();
        }
    }

    private int CountCorrectPlacements()
    {
        if (placements == null)
        {
            return 0;
        }

        int count = 0;

        for (int i = 0; i < placements.Length; i++)
        {
            if (placements[i] != null && placements[i].IsCorrectlyPlaced)
            {
                count++;
            }
        }

        return count;
    }
}
