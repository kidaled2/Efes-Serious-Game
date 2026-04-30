using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DisallowMultipleComponent]
public class SnapZonePlacementAuthoring : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MouseSnapZone snapZone;
    [SerializeField] private Transform snapPoint;
    [SerializeField] private Renderer pulseRenderer;

    [Header("Gizmos")]
    [SerializeField] private Color anchorColor = new Color(0.2f, 0.75f, 1f, 1f);
    [SerializeField] private Color snapRadiusColor = new Color(0.2f, 0.95f, 1f, 0.75f);
    [SerializeField] private Color pulseBoundsColor = new Color(0.1f, 0.35f, 1f, 0.9f);

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignReferences();
    }

    private void Reset()
    {
        AutoAssignReferences();
    }

    private void OnDrawGizmosSelected()
    {
        AutoAssignReferences();

        Vector3 anchorPosition = transform.position;
        Vector3 snapPosition = snapPoint != null ? snapPoint.position : anchorPosition;

        Color previousColor = Gizmos.color;
        Gizmos.color = anchorColor;
        Gizmos.DrawSphere(anchorPosition, 0.08f);
        Gizmos.DrawLine(anchorPosition, snapPosition);

        Gizmos.color = snapRadiusColor;
        Gizmos.DrawWireSphere(snapPosition, snapZone != null ? snapZone.SnapRadius : 0.5f);

        if (pulseRenderer != null)
        {
            Bounds pulseBounds = pulseRenderer.bounds;
            Gizmos.color = pulseBoundsColor;
            Gizmos.DrawWireCube(pulseBounds.center, pulseBounds.size);
        }

        Gizmos.color = previousColor;

        Handles.Label(anchorPosition + Vector3.up * 0.18f, "Placement Anchor");
        Handles.Label(snapPosition + Vector3.up * 0.18f, "Snap Point");
    }

    private void AutoAssignReferences()
    {
        if (snapZone == null && transform.parent != null)
        {
            snapZone = transform.parent.GetComponent<MouseSnapZone>();
        }

        if (snapPoint == null)
        {
            Transform child = transform.Find("SnapPoint");
            snapPoint = child != null ? child : null;
        }

        if (pulseRenderer == null)
        {
            Transform child = transform.Find("SnapZonePulseVisual");
            pulseRenderer = child != null ? child.GetComponent<Renderer>() : null;
        }
    }
#endif
}
