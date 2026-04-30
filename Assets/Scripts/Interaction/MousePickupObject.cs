using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public class MousePickupObject : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private StatueInfoData statueInfo;

    [Header("Pickup")]
    [SerializeField] private bool canBePickedUp = true;
    [SerializeField] private bool canBePickedUpWhenSnapped;
    [SerializeField] private float followSharpness = 25f;
    [SerializeField] private bool disableCollidersWhileHeld;
    [SerializeField] private Vector3 holdLocalOffset;
    [SerializeField] private float heldScaleMultiplier = 1f;
    [FormerlySerializedAs("scrollRotationSpeed")]
    [SerializeField] private float heldRotationStepDegrees = 180f;
    [FormerlySerializedAs("keyRotationSpeed")]
    [SerializeField] private float heldRotationSpeed = 720f;

    [Header("Snap")]
    [SerializeField] private bool lockRigidbodyOnSnap = true;
    [SerializeField] private bool makeDynamicOnDrop;
    [SerializeField] private bool dropUsesGravity = true;

    private Rigidbody cachedRigidbody;
    private Collider[] cachedColliders;
    private bool[] originalColliderStates;
    private bool originalUseGravity;
    private bool originalIsKinematic;
    private RigidbodyConstraints originalConstraints;
    private Vector3 originalLocalScale;
    private float currentHoldYawOffset;
    private float targetHoldYawOffset;
    private MouseSnapZone currentSnapZone;

    public bool CanBePickedUp => canBePickedUp && (!IsSnapped || canBePickedUpWhenSnapped);
    public bool CanBePickedUpWhenSnapped => canBePickedUpWhenSnapped;
    public StatueInfoData StatueInfo => statueInfo;
    public bool IsHeld { get; private set; }
    public bool IsSnapped { get; private set; }
    public bool IsAvailableInWorld => !IsHeld && !IsSnapped;

    private void Awake()
    {
        RefreshCachedReferences();
        originalLocalScale = transform.localScale;
    }

    public void SetCanBePickedUpWhenSnapped(bool value)
    {
        canBePickedUpWhenSnapped = value;
    }

    public bool BeginHold()
    {
        if (!CanBePickedUp)
        {
            return false;
        }

        RefreshCachedReferences();
        CacheRigidbodyState();
        CacheColliderStates();

        originalLocalScale = transform.localScale;
        currentHoldYawOffset = 0f;
        targetHoldYawOffset = 0f;

        if (currentSnapZone != null)
        {
            currentSnapZone.ClearSnappedObject(this);
            currentSnapZone = null;
        }

        IsHeld = true;
        IsSnapped = false;

        if (cachedRigidbody != null)
        {
            ClearRigidbodyMotionIfDynamic();
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;
            cachedRigidbody.constraints = RigidbodyConstraints.None;
        }

        if (disableCollidersWhileHeld)
        {
            SetCollidersEnabled(false);
        }

        return true;
    }

    public void RequestHeldYawStep()
    {
        if (!IsHeld || heldRotationStepDegrees == 0f || heldRotationSpeed <= 0f)
        {
            return;
        }

        targetHoldYawOffset += heldRotationStepDegrees;
    }

    public void TickHold(Transform holdPoint, float deltaTime)
    {
        if (!IsHeld || holdPoint == null)
        {
            return;
        }

        currentHoldYawOffset = Mathf.MoveTowards(
            currentHoldYawOffset,
            targetHoldYawOffset,
            heldRotationSpeed * deltaTime);

        float lerp = 1f - Mathf.Exp(-followSharpness * deltaTime);
        Vector3 targetPosition = holdPoint.TransformPoint(holdLocalOffset);
        Quaternion targetRotation = holdPoint.rotation * Quaternion.Euler(0f, currentHoldYawOffset, 0f);
        Vector3 targetScale = originalLocalScale * Mathf.Max(0.01f, heldScaleMultiplier);

        transform.position = Vector3.Lerp(transform.position, targetPosition, lerp);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, lerp);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, lerp);
    }

    public void Drop()
    {
        if (!IsHeld)
        {
            return;
        }

        IsHeld = false;
        RestoreColliderStates();
        RestoreHeldScale();

        if (makeDynamicOnDrop && cachedRigidbody != null)
        {
            DisableIllegalDynamicMeshColliders();
            ClearRigidbodyMotionIfDynamic();
            cachedRigidbody.useGravity = dropUsesGravity;
            cachedRigidbody.isKinematic = false;
            cachedRigidbody.constraints = RigidbodyConstraints.None;
            return;
        }

        RestoreRigidbodyState();
    }

    public void SnapTo(Transform snapPoint, bool disableColliders, bool freezeRigidbody, MouseSnapZone snapZone = null)
    {
        if (snapPoint == null)
        {
            return;
        }

        IsHeld = false;
        IsSnapped = true;
        currentSnapZone = snapZone;

        RestoreColliderStates();
        RestoreHeldScale();
        transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);

        if (cachedRigidbody != null)
        {
            ClearRigidbodyMotionIfDynamic();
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

    public void ClearSnapZone(MouseSnapZone snapZone)
    {
        if (currentSnapZone == snapZone)
        {
            currentSnapZone = null;
            IsSnapped = false;
        }
    }

    private void RefreshCachedReferences()
    {
        cachedRigidbody = GetComponent<Rigidbody>();
        cachedColliders = GetComponentsInChildren<Collider>(true);
    }

    private void DisableIllegalDynamicMeshColliders()
    {
        MeshCollider[] meshColliders = GetComponentsInChildren<MeshCollider>(true);

        for (int i = 0; i < meshColliders.Length; i++)
        {
            MeshCollider meshCollider = meshColliders[i];

            if (meshCollider == null || meshCollider.convex)
            {
                continue;
            }

            meshCollider.enabled = false;
        }

        RefreshCachedReferences();
    }

    private void ClearRigidbodyMotionIfDynamic()
    {
        if (cachedRigidbody == null || cachedRigidbody.isKinematic)
        {
            return;
        }

        cachedRigidbody.velocity = Vector3.zero;
        cachedRigidbody.angularVelocity = Vector3.zero;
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

    private void CacheColliderStates()
    {
        if (cachedColliders == null)
        {
            originalColliderStates = null;
            return;
        }

        originalColliderStates = new bool[cachedColliders.Length];

        for (int i = 0; i < cachedColliders.Length; i++)
        {
            originalColliderStates[i] = cachedColliders[i] != null && cachedColliders[i].enabled;
        }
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

    private void RestoreColliderStates()
    {
        if (cachedColliders == null || originalColliderStates == null)
        {
            return;
        }

        int count = Mathf.Min(cachedColliders.Length, originalColliderStates.Length);

        for (int i = 0; i < count; i++)
        {
            if (cachedColliders[i] != null)
            {
                cachedColliders[i].enabled = originalColliderStates[i];
            }
        }
    }

    private void RestoreHeldScale()
    {
        if (originalLocalScale != Vector3.zero)
        {
            transform.localScale = originalLocalScale;
        }
    }

    private void SetCollidersEnabled(bool enabled)
    {
        if (cachedColliders == null)
        {
            return;
        }

        for (int i = 0; i < cachedColliders.Length; i++)
        {
            if (cachedColliders[i] != null)
            {
                cachedColliders[i].enabled = enabled;
            }
        }
    }
}
