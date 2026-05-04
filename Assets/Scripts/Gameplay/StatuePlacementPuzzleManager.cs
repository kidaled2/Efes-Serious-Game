using System;
using UnityEngine;

[DisallowMultipleComponent]
public class StatuePlacementPuzzleManager : MonoBehaviour
{
    public event Action<int, int> ProgressChanged;
    public event Action Completed;

    [Serializable]
    private class StatuePlacement
    {
        [SerializeField] private MouseSnapZone snapZone;
        [SerializeField] private MousePickupObject expectedStatue;
        [SerializeField] private string correctTitle = "Doğru yerleştirme.";
        [TextArea(2, 5)]
        [SerializeField] private string correctMessage;
        [SerializeField] private string wrongTitle = "Yanlış yerleştirme.";
        [TextArea(2, 5)]
        [SerializeField] private string wrongMessage;

        public MouseSnapZone SnapZone => snapZone;
        public MousePickupObject ExpectedStatue => expectedStatue;
        public string CorrectTitle => correctTitle;
        public string CorrectMessage => correctMessage;
        public string WrongTitle => wrongTitle;
        public string WrongMessage => wrongMessage;

        public bool IsCorrectlyPlaced => snapZone != null
            && expectedStatue != null
            && snapZone.SnappedObject == expectedStatue;
    }

    [Header("Placements")]
    [SerializeField] private StatuePlacement[] placements = Array.Empty<StatuePlacement>();

    [Header("Gate")]
    [SerializeField] private Transform gateRoot;
    [SerializeField] private float openGateLocalY = 5.88f;
    [SerializeField] private float gateMoveSpeed = 1.5f;
    [SerializeField] private AudioSource gateAudioSource;
    [SerializeField] private AudioClip gateOpenClip;
    [SerializeField] private float gateOpenVolume = 1f;

    [Header("UI")]
    [SerializeField] private QuestListUI questListUI;
    [SerializeField] private StatueInfoPanel feedbackPanel;
    [SerializeField] private float feedbackDisplaySeconds = 5f;

    private MousePickupObject[] lastSnappedObjects = Array.Empty<MousePickupObject>();
    private int lastCompletedCount = -1;
    private bool puzzleCompleted;
    private bool gateOpenSoundPlayed;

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
        UpdateGate();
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
            StatuePlacement zonePlacement = placements[i];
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

    private void ShowFeedback(StatuePlacement zonePlacement, MousePickupObject snappedObject)
    {
        if (feedbackPanel == null)
        {
            return;
        }

        StatuePlacement statuePlacement = FindPlacementForObject(snappedObject);

        if (statuePlacement == null)
        {
            feedbackPanel.ShowMessage(
                "Yanlış yerleştirme.",
                "Bu heykel bu kaideye ait değil.",
                feedbackDisplaySeconds);
            return;
        }

        bool isCorrect = zonePlacement == statuePlacement;
        string title = isCorrect ? statuePlacement.CorrectTitle : statuePlacement.WrongTitle;
        string message = isCorrect ? statuePlacement.CorrectMessage : statuePlacement.WrongMessage;

        feedbackPanel.ShowMessage(title, message, feedbackDisplaySeconds);
    }

    private StatuePlacement FindPlacementForObject(MousePickupObject pickupObject)
    {
        if (pickupObject == null || placements == null)
        {
            return null;
        }

        for (int i = 0; i < placements.Length; i++)
        {
            StatuePlacement placement = placements[i];

            if (placement != null && placement.ExpectedStatue == pickupObject)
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
            questListUI?.SetStatuePlacementProgress(completedCount, totalPlacements);
            ProgressChanged?.Invoke(completedCount, totalPlacements);
            lastCompletedCount = completedCount;
        }

        if (!puzzleCompleted && totalPlacements > 0 && completedCount >= totalPlacements)
        {
            puzzleCompleted = true;
            Completed?.Invoke();
            PlayGateOpenSound();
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

    private void UpdateGate()
    {
        if (!puzzleCompleted || gateRoot == null)
        {
            return;
        }

        Vector3 localPosition = gateRoot.localPosition;
        localPosition.y = Mathf.MoveTowards(
            localPosition.y,
            openGateLocalY,
            Mathf.Max(0.01f, gateMoveSpeed) * Time.deltaTime);
        gateRoot.localPosition = localPosition;
    }

    private void PlayGateOpenSound()
    {
        if (gateOpenSoundPlayed || gateOpenClip == null)
        {
            return;
        }

        gateOpenSoundPlayed = true;
        float volume = Mathf.Clamp01(gateOpenVolume);

        if (gateAudioSource != null)
        {
            gateAudioSource.PlayOneShot(gateOpenClip, volume);
            return;
        }

        Vector3 soundPosition = gateRoot != null ? gateRoot.position : transform.position;
        AudioSource.PlayClipAtPoint(gateOpenClip, soundPosition, volume);
    }
}
