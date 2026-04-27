using UnityEngine;

[CreateAssetMenu(fileName = "StatueInfoData", menuName = "Efes/Statue Info Data")]
public class StatueInfoData : ScriptableObject
{
    [SerializeField] private string displayName;
    [TextArea(4, 10)]
    [SerializeField] private string longDescription;

    public string DisplayName => displayName;
    public string LongDescription => longDescription;
}
