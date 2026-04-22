using UnityEngine;

[DisallowMultipleComponent]
public class MousePickupObject : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private bool canBePickedUp = true;
    [SerializeField] private float followSharpness = 25f;

    [Header("Snap")]
    [SerializeField] private bool lockRigidbodyOnSnap = true;

    private Rigidbody cachedRigidbody;
    private Collider[] cachedColliders;
    private bool originalUseGravity;
    private bool originalIsKinematic;
    private RigidbodyConstraints originalConstraints;

    public bool CanBePickedUp => canBePickedUp && !IsSnapped;
    public bool IsHeld { get; private set; }
    public bool IsSnapped { get; private set; }

    private void Awake()
    {
        cachedRigidbody = GetComponent<Rigidbody>();
        cachedColliders = GetComponentsInChildren<Collider>();
    }

    public bool BeginHold()
    {
        if (!CanBePickedUp)
        {
            return false;
        }

        CacheRigidbodyState();

        IsHeld = true;
        IsSnapped = false;

        if (cachedRigidbody != null)
        {
            cachedRigidbody.velocity = Vector3.zero;
            cachedRigidbody.angularVelocity = Vector3.zero;
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;
        }

        return true;
    }

    public void TickHold(Transform holdPoint, float deltaTime)
    {
        if (!IsHeld || holdPoint == null)
        {
            return;
        }

        float lerp = 1f - Mathf.Exp(-followSharpness * deltaTime);
        transform.position = Vector3.Lerp(transform.position, holdPoint.position, lerp);
        transform.rotation = Quaternion.Slerp(transform.rotation, holdPoint.rotation, lerp);
    }

    public void Drop()
    {
        if (!IsHeld)
        {
            return;
        }

        IsHeld = false;
        RestoreRigidbodyState();
    }

    public void SnapTo(Transform snapPoint, bool disableColliders, bool freezeRigidbody)
    {
        if (snapPoint == null)
        {
            return;
        }

        IsHeld = false;
        IsSnapped = true;

        transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);

        if (cachedRigidbody != null)
        {
            cachedRigidbody.velocity = Vector3.zero;
            cachedRigidbody.angularVelocity = Vector3.zero;
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;

            if (freezeRigidbody || lockRigidbodyOnSnap)
            {
                cachedRigidbody.constraints = RigidbodyConstraints.FreezeAll;
            }
        }

        if (disableColliders)
        {
            SetCollidersEnabled(false);
        }
    }

    private void CacheRigidbodyState()
    {
        if (cachedRigidbody == null)
        {
            return;
        }

        originalUseGravity = cachedRigidbody.useGravity;
        originalIsKinematic = cachedRigidbody.isKinematic;
        originalConstraints = cachedRigidbody.constraints;
    }

    private void RestoreRigidbodyState()
    {
        if (cachedRigidbody == null)
        {
            return;
        }

        cachedRigidbody.useGravity = originalUseGravity;
        cachedRigidbody.isKinematic = originalIsKinematic;
        cachedRigidbody.constraints = originalConstraints;
    }

    private void SetCollidersEnabled(bool enabled)
    {
        for (int i = 0; i < cachedColliders.Length; i++)
        {
            cachedColliders[i].enabled = enabled;
        }
    }
}
