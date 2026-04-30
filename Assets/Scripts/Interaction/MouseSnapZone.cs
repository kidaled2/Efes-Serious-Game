using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class MouseSnapZone : MonoBehaviour
{
    private static readonly List<MouseSnapZone> ActiveZones = new List<MouseSnapZone>();

    [Header("Rules")]
    [SerializeField] private string acceptedTag = "";
    [SerializeField] private MousePickupObject acceptedObject;
    [SerializeField] private bool oneShot = true;

    [Header("Snap")]
    [SerializeField] private Transform snapPoint;
    [SerializeField] private float snapRadius = 1f;
    [SerializeField] private bool disableCollidersOnSnap;
    [SerializeField] private bool freezeRigidbodyOnSnap = true;

    [Header("Editor Visual")]
    [SerializeField] private bool showEditorVisual = true;
    [SerializeField] private Vector3 editorVisualSize = new Vector3(1f, 2f, 1f);
    [SerializeField] private Color editorVisualColor = new Color(0f, 1f, 0f, 0.25f);

    [Header("Events")]
    [SerializeField] private UnityEvent<GameObject> onSnapped = new UnityEvent<GameObject>();

    private MousePickupObject snappedObject;

    public UnityEvent<GameObject> OnSnapped => onSnapped;
    public bool IsOccupied => snappedObject != null;
    public MousePickupObject SnappedObject => snappedObject;
    public Vector3 SnapPosition => GetSnapPosition();
    public Quaternion SnapRotation => GetSnapRotation();
    public float SnapRadius => Mathf.Max(0f, snapRadius);

    private void Reset()
    {
        snapPoint = transform;
    }

    private void OnEnable()
    {
        if (!ActiveZones.Contains(this))
        {
            ActiveZones.Add(this);
        }
    }

    private void OnDisable()
    {
        ActiveZones.Remove(this);
    }

    public static MouseSnapZone FindBestZoneFor(MousePickupObject pickupObject)
    {
        MouseSnapZone bestZone = null;
        float bestDistanceSqr = float.MaxValue;

        for (int i = 0; i < ActiveZones.Count; i++)
        {
            MouseSnapZone zone = ActiveZones[i];

            if (zone == null || !zone.CanAccept(pickupObject) || !zone.IsInRange(pickupObject))
            {
                continue;
            }

            Vector3 snapPosition = zone.GetSnapPosition();
            float distanceSqr = (pickupObject.transform.position - snapPosition).sqrMagnitude;

            if (distanceSqr < bestDistanceSqr)
            {
                bestDistanceSqr = distanceSqr;
                bestZone = zone;
            }
        }

        return bestZone;
    }

    public bool TrySnap(MousePickupObject pickupObject)
    {
        if (!CanAccept(pickupObject) || !IsInRange(pickupObject))
        {
            return false;
        }

        Transform targetSnapPoint = snapPoint != null ? snapPoint : transform;
        pickupObject.SnapTo(targetSnapPoint, disableCollidersOnSnap, freezeRigidbodyOnSnap, this);

        snappedObject = pickupObject;
        onSnapped?.Invoke(pickupObject.gameObject);
        return true;
    }

    public void ClearSnappedObject(MousePickupObject pickupObject)
    {
        if (pickupObject == null || snappedObject != pickupObject)
        {
            return;
        }

        snappedObject.ClearSnapZone(this);
        snappedObject = null;
    }

    public bool CanAccept(MousePickupObject pickupObject)
    {
        if (pickupObject == null)
        {
            return false;
        }

        if (oneShot && snappedObject != null && snappedObject != pickupObject)
        {
            return false;
        }

        if (acceptedObject != null)
        {
            return pickupObject == acceptedObject;
        }

        if (!string.IsNullOrWhiteSpace(acceptedTag))
        {
            return pickupObject.CompareTag(acceptedTag);
        }

        return true;
    }

    public bool IsInRange(MousePickupObject pickupObject)
    {
        if (pickupObject == null)
        {
            return false;
        }

        float radius = Mathf.Max(0f, snapRadius);
        float distanceSqr = (pickupObject.transform.position - GetSnapPosition()).sqrMagnitude;
        return distanceSqr <= radius * radius;
    }

    private Vector3 GetSnapPosition()
    {
        return snapPoint != null ? snapPoint.position : transform.position;
    }

    private Quaternion GetSnapRotation()
    {
        return snapPoint != null ? snapPoint.rotation : transform.rotation;
    }

    private Vector3 GetEditorVisualSize()
    {
        return new Vector3(
            Mathf.Max(0.01f, editorVisualSize.x),
            Mathf.Max(0.01f, editorVisualSize.y),
            Mathf.Max(0.01f, editorVisualSize.z));
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!showEditorVisual || Camera.current == null || Camera.current.cameraType != CameraType.SceneView)
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        Gizmos.matrix = Matrix4x4.TRS(GetSnapPosition(), GetSnapRotation(), Vector3.one);

        Color fillColor = editorVisualColor;
        Gizmos.color = fillColor;
        Gizmos.DrawCube(Vector3.zero, GetEditorVisualSize());

        Color wireColor = new Color(fillColor.r, fillColor.g, fillColor.b, 1f);
        Gizmos.color = wireColor;
        Gizmos.DrawWireCube(Vector3.zero, GetEditorVisualSize());

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(GetSnapPosition(), Mathf.Max(0f, snapRadius));
    }
#endif
}
