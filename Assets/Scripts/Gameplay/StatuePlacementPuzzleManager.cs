using System;
using UnityEngine;

[DisallowMultipleComponent]
public class StatuePlacementPuzzleManager : MonoBehaviour
{
    [Serializable]
    private class StatuePlacement
    {
        [SerializeField] private MouseSnapZone snapZone;
        [SerializeField] private MousePickupObject expectedStatue;

        public bool IsCorrectlyPlaced => snapZone != null
            && expectedStatue != null
            && snapZone.SnappedObject == expectedStatue;
    }

    [Header("Placements")]
    [SerializeField] private StatuePlacement[] placements = Array.Empty<StatuePlacement>();

    [Header("Gate")]
    [SerializeField] private Transform gateRoot;
    [SerializeField] private float openGateLocalY = 3.75f;
    [SerializeField] private float gateMoveSpeed = 1.5f;
    [SerializeField] private AudioSource gateAudioSource;
    [SerializeField] private AudioClip gateOpenClip;
    [SerializeField] private float gateOpenVolume = 1f;

    [Header("UI")]
    [SerializeField] private QuestListUI questListUI;

    private int lastCompletedCount = -1;
    private bool puzzleCompleted;
    private bool gateOpenSoundPlayed;

    private int TotalPlacements => placements != null ? placements.Length : 0;

    private void Start()
    {
        UpdateProgress(forceUpdate: true);
    }

    private void Update()
    {
        UpdateProgress(forceUpdate: false);
        UpdateGate();
    }

    private void UpdateProgress(bool forceUpdate)
    {
        int completedCount = CountCorrectPlacements();
        int totalPlacements = TotalPlacements;

        if (forceUpdate || completedCount != lastCompletedCount)
        {
            questListUI?.SetStatuePlacementProgress(completedCount, totalPlacements);
            lastCompletedCount = completedCount;
        }

        if (!puzzleCompleted && totalPlacements > 0 && completedCount >= totalPlacements)
        {
            puzzleCompleted = true;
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
