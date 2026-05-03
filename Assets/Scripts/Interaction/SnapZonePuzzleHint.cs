using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class SnapZonePuzzleHint : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MouseSnapZone snapZone;
    [SerializeField] private Renderer pulseRenderer;
    [SerializeField] private TextMeshPro hintText;
    [SerializeField] private Renderer backgroundRenderer;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private MousePickupInteractor pickupInteractor;

    [Header("Hint")]
    [SerializeField] private Transform hintPositionTarget;
    [SerializeField] private string hintMessage;
    [SerializeField] private float hintRange = 4f;
    [SerializeField] private Vector3 hintWorldOffset = new Vector3(1f, 1.4f, 0f);
    [SerializeField] private float hintWorldScale = 0.1f;
    [SerializeField] private bool facePlayerCamera;

    [Header("Activation")]
    [SerializeField] private string acceptedHeldObjectTag = "StatuePickup";

    [Header("Pulse")]
    [SerializeField] private Color pulseColor = new Color(0.105f, 0.165f, 0.42f, 1f);
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minEmission = 0.15f;
    [SerializeField] private float maxEmission = 2f;

    private Renderer[] hintRenderers;
    private Material runtimePulseMaterial;
    private Color originalEmissionColor;
    private Color originalBaseColor;
    private bool originalEmissionKeyword;
    private MaterialGlobalIlluminationFlags originalGlobalIlluminationFlags;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private const float BackgroundDepthOffset = 0.03f;
    private const float BackgroundHorizontalPadding = 0.35f;
    private const float BackgroundVerticalPadding = 0.18f;
    private const float BackgroundMinWidth = 0.8f;
    private const float BackgroundMinHeight = 0.28f;

    private void Awake()
    {
        if (snapZone == null)
        {
            snapZone = GetComponent<MouseSnapZone>();
        }

        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>();
        }

        CachePulseMaterial();
        CacheHintText();
    }

    private void LateUpdate()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        bool isEmpty = snapZone == null || !snapZone.IsOccupied;
        UpdatePulse(isEmpty && IsHeldAcceptedObject());
        UpdateHint(isEmpty);
    }

    private bool IsHeldAcceptedObject()
    {
        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>();
        }

        MousePickupObject heldObject = pickupInteractor != null ? pickupInteractor.HeldObject : null;

        if (heldObject == null)
        {
            return false;
        }

        return string.IsNullOrWhiteSpace(acceptedHeldObjectTag)
            || heldObject.CompareTag(acceptedHeldObjectTag);
    }

    private void OnDisable()
    {
        RestorePulseMaterial();
        SetHintVisible(false);
    }

    private void OnDestroy()
    {
        if (runtimePulseMaterial != null)
        {
            Destroy(runtimePulseMaterial);
        }
    }

    private void CachePulseMaterial()
    {
        if (pulseRenderer == null)
        {
            return;
        }

        runtimePulseMaterial = pulseRenderer.material;

        if (runtimePulseMaterial == null)
        {
            return;
        }

        originalEmissionColor = runtimePulseMaterial.HasProperty(EmissionColorId)
            ? runtimePulseMaterial.GetColor(EmissionColorId)
            : Color.black;

        if (runtimePulseMaterial.HasProperty(BaseColorId))
        {
            originalBaseColor = runtimePulseMaterial.GetColor(BaseColorId);
        }
        else if (runtimePulseMaterial.HasProperty(ColorId))
        {
            originalBaseColor = runtimePulseMaterial.GetColor(ColorId);
        }
        else
        {
            originalBaseColor = pulseColor;
        }

        originalEmissionKeyword = runtimePulseMaterial.IsKeywordEnabled("_EMISSION");
        originalGlobalIlluminationFlags = runtimePulseMaterial.globalIlluminationFlags;
    }

    private void CacheHintText()
    {
        if (hintText == null)
        {
            return;
        }

        hintText.text = hintMessage;
        hintText.gameObject.SetActive(true);
        hintText.ForceMeshUpdate();
        hintRenderers = hintText.GetComponentsInChildren<Renderer>(true);
        SetHintVisible(false);
    }

    private void UpdatePulse(bool isEmpty)
    {
        if (pulseRenderer == null)
        {
            return;
        }

        pulseRenderer.enabled = isEmpty;

        if (!isEmpty)
        {
            RestorePulseMaterial();
            return;
        }

        if (runtimePulseMaterial == null)
        {
            CachePulseMaterial();
        }

        if (runtimePulseMaterial == null)
        {
            return;
        }

        float pulse = Mathf.Lerp(minEmission, maxEmission, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
        Color baseColor = new Color(pulseColor.r, pulseColor.g, pulseColor.b, originalBaseColor.a);

        if (runtimePulseMaterial.HasProperty(BaseColorId))
        {
            runtimePulseMaterial.SetColor(BaseColorId, baseColor);
        }

        if (runtimePulseMaterial.HasProperty(ColorId))
        {
            runtimePulseMaterial.SetColor(ColorId, baseColor);
        }

        if (runtimePulseMaterial.HasProperty(EmissionColorId))
        {
            runtimePulseMaterial.EnableKeyword("_EMISSION");
            runtimePulseMaterial.SetColor(EmissionColorId, pulseColor * pulse);
            runtimePulseMaterial.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
    }

    private void UpdateHint(bool isEmpty)
    {
        if (!isEmpty || hintText == null || playerCamera == null)
        {
            SetHintVisible(false);
            return;
        }

        Vector3 hintBasePosition = GetHintBasePosition();
        bool shouldShow = Vector3.Distance(playerCamera.position, hintBasePosition) <= Mathf.Max(0f, hintRange);
        SetHintVisible(shouldShow);

        if (!shouldShow)
        {
            return;
        }

        Transform hintTransform = hintText.transform;
        Vector3 hintPosition = hintBasePosition + hintWorldOffset;
        Quaternion hintRotation = GetHintRotation(hintPosition);

        hintTransform.position = hintPosition;
        hintTransform.rotation = hintRotation;

        SetWorldScale(hintTransform, Vector3.one * Mathf.Max(0.001f, hintWorldScale));
        UpdateBackgroundTransform(hintPosition, hintRotation);
    }

    private Vector3 GetHintBasePosition()
    {
        if (hintPositionTarget != null)
        {
            return hintPositionTarget.position;
        }

        return snapZone != null ? snapZone.SnapPosition : transform.position;
    }

    private Quaternion GetHintRotation(Vector3 hintPosition)
    {
        if (facePlayerCamera && playerCamera != null)
        {
            Vector3 lookDirection = hintPosition - playerCamera.position;

            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                return Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
            }
        }

        return (snapZone != null ? snapZone.SnapRotation : transform.rotation) * Quaternion.Euler(0f, 180f, 0f);
    }

    private void UpdateBackgroundTransform(Vector3 hintPosition, Quaternion hintRotation)
    {
        if (backgroundRenderer == null)
        {
            return;
        }

        Transform backgroundTransform = backgroundRenderer.transform;
        backgroundTransform.position = hintPosition + hintRotation * Vector3.forward * BackgroundDepthOffset;
        backgroundTransform.rotation = hintRotation;
        SetWorldScale(backgroundTransform, GetBackgroundWorldScale());
    }

    private Vector3 GetBackgroundWorldScale()
    {
        hintText.ForceMeshUpdate();

        Bounds textBounds = hintText.textBounds;
        Vector3 textScale = hintText.transform.lossyScale;
        float width = Mathf.Abs(textBounds.size.x * textScale.x) + BackgroundHorizontalPadding;
        float height = Mathf.Abs(textBounds.size.y * textScale.y) + BackgroundVerticalPadding;

        return new Vector3(
            Mathf.Max(BackgroundMinWidth, width),
            Mathf.Max(BackgroundMinHeight, height),
            1f);
    }

    private void RestorePulseMaterial()
    {
        if (runtimePulseMaterial == null)
        {
            return;
        }

        if (runtimePulseMaterial.HasProperty(BaseColorId))
        {
            runtimePulseMaterial.SetColor(BaseColorId, originalBaseColor);
        }

        if (runtimePulseMaterial.HasProperty(ColorId))
        {
            runtimePulseMaterial.SetColor(ColorId, originalBaseColor);
        }

        if (runtimePulseMaterial.HasProperty(EmissionColorId))
        {
            runtimePulseMaterial.SetColor(EmissionColorId, originalEmissionColor);
            runtimePulseMaterial.globalIlluminationFlags = originalGlobalIlluminationFlags;

            if (originalEmissionKeyword)
            {
                runtimePulseMaterial.EnableKeyword("_EMISSION");
            }
            else
            {
                runtimePulseMaterial.DisableKeyword("_EMISSION");
            }
        }
    }

    private void SetHintVisible(bool visible)
    {
        if (backgroundRenderer != null)
        {
            backgroundRenderer.enabled = visible;
        }

        if (hintText == null)
        {
            return;
        }

        if (!hintText.gameObject.activeSelf)
        {
            hintText.gameObject.SetActive(true);
        }

        hintText.enabled = visible;

        if (hintRenderers == null)
        {
            hintRenderers = hintText.GetComponentsInChildren<Renderer>(true);
        }

        for (int i = 0; i < hintRenderers.Length; i++)
        {
            if (hintRenderers[i] != null)
            {
                hintRenderers[i].enabled = visible;
            }
        }
    }

    private static void SetWorldScale(Transform target, Vector3 worldScale)
    {
        Transform parent = target.parent;

        if (parent == null)
        {
            target.localScale = worldScale;
            return;
        }

        Vector3 parentScale = parent.lossyScale;
        target.localScale = new Vector3(
            SafeDivide(worldScale.x, parentScale.x),
            SafeDivide(worldScale.y, parentScale.y),
            SafeDivide(worldScale.z, parentScale.z));
    }

    private static float SafeDivide(float value, float divisor)
    {
        return Mathf.Abs(divisor) > 0.0001f ? value / divisor : value;
    }
}
