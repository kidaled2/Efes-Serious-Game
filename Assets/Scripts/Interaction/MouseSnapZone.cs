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

    [Header("Events")]
    [SerializeField] private UnityEvent<GameObject> onSnapped = new UnityEvent<GameObject>();

    private bool hasSnappedObject;

    public UnityEvent<GameObject> OnSnapped => onSnapped;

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
        pickupObject.SnapTo(targetSnapPoint, disableCollidersOnSnap, freezeRigidbodyOnSnap);

        hasSnappedObject = true;
        onSnapped?.Invoke(pickupObject.gameObject);
        return true;
    }

    public bool CanAccept(MousePickupObject pickupObject)
    {
        if (pickupObject == null)
        {
            return false;
        }

        if (oneShot && hasSnappedObject)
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(GetSnapPosition(), Mathf.Max(0f, snapRadius));
    }
}
