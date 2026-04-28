using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class QuestListUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statuePlacementText;
    [SerializeField] private string statuePlacementFormat = "Yerleştirilen Heykeller: {0}/{1}";

    public void SetStatuePlacementProgress(int completedCount, int totalCount)
    {
        if (statuePlacementText == null)
        {
            return;
        }

        statuePlacementText.text = string.Format(
            statuePlacementFormat,
            Mathf.Max(0, completedCount),
            Mathf.Max(0, totalCount));
    }
}
