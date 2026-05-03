using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class StatuePuzzleHint : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MousePickupObject pickupObject;
    [SerializeField] private TextMeshPro hintText;
    [SerializeField] private Renderer backgroundRenderer;
    [SerializeField] private Transform playerCamera;

    [Header("Hint")]
    [SerializeField] private string hintMessage;
    [SerializeField] private float hintRange = 4f;
    [SerializeField] private Vector3 hintWorldOffset = new Vector3(0f, 0.45f, 0f);
    [SerializeField] private float hintWorldScale = 0.08f;

    [Header("Glow")]
    [SerializeField] private Color pulseColor = Color.green;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minEmission;
    [SerializeField] private float maxEmission = 1.6f;

    private Renderer[] renderers;
    private Renderer[] hintRenderers;
    private Material[][] runtimeMaterials;
    private Color[][] originalEmissionColors;
    private bool[][] originalEmissionKeywords;
    private MaterialGlobalIlluminationFlags[][] originalGlobalIlluminationFlags;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private const float BackgroundDepthOffset = 0.03f;
    private const float BackgroundHorizontalPadding = 0.35f;
    private const float BackgroundVerticalPadding = 0.18f;
    private const float BackgroundMinWidth = 0.8f;
    private const float BackgroundMinHeight = 0.28f;

    private void Awake()
    {
        if (pickupObject == null)
        {
            pickupObject = GetComponent<MousePickupObject>();
        }

        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        if (hintText != null)
        {
            hintText.text = hintMessage;
            hintText.gameObject.SetActive(true);
            hintText.ForceMeshUpdate();
            hintRenderers = hintText.GetComponentsInChildren<Renderer>(true);
            SetHintVisible(false);
        }

        CacheRuntimeMaterials();
    }

    private void LateUpdate()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        bool isAvailable = pickupObject == null || pickupObject.IsAvailableInWorld;
        UpdateGlow(isAvailable);
        UpdateHint(isAvailable);
    }

    private void OnDisable()
    {
        RestoreEmission();

        if (hintText != null)
        {
            SetHintVisible(false);
        }
    }

    private void OnDestroy()
    {
        if (runtimeMaterials == null)
        {
            return;
        }

        for (int rendererIndex = 0; rendererIndex < runtimeMaterials.Length; rendererIndex++)
        {
            Material[] materials = runtimeMaterials[rendererIndex];

            if (materials == null)
            {
                continue;
            }

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                if (materials[materialIndex] != null)
                {
                    Destroy(materials[materialIndex]);
                }
            }
        }
    }

    private void CacheRuntimeMaterials()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        runtimeMaterials = new Material[renderers.Length][];
        originalEmissionColors = new Color[renderers.Length][];
        originalEmissionKeywords = new bool[renderers.Length][];
        originalGlobalIlluminationFlags = new MaterialGlobalIlluminationFlags[renderers.Length][];

        for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
        {
            Renderer currentRenderer = renderers[rendererIndex];

            if (currentRenderer == null
                || currentRenderer == backgroundRenderer
                || (hintText != null && currentRenderer.transform.IsChildOf(hintText.transform)))
            {
                continue;
            }

            Material[] materials = currentRenderer.materials;
            runtimeMaterials[rendererIndex] = materials;
            originalEmissionColors[rendererIndex] = new Color[materials.Length];
            originalEmissionKeywords[rendererIndex] = new bool[materials.Length];
            originalGlobalIlluminationFlags[rendererIndex] = new MaterialGlobalIlluminationFlags[materials.Length];

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];

                if (material == null)
                {
                    continue;
                }

                originalEmissionColors[rendererIndex][materialIndex] =
                    material.HasProperty(EmissionColorId) ? material.GetColor(EmissionColorId) : Color.black;
                originalEmissionKeywords[rendererIndex][materialIndex] = material.IsKeywordEnabled("_EMISSION");
                originalGlobalIlluminationFlags[rendererIndex][materialIndex] = material.globalIlluminationFlags;
            }
        }
    }

    private void UpdateGlow(bool isAvailable)
    {
        if (runtimeMaterials == null)
        {
            CacheRuntimeMaterials();
        }

        if (runtimeMaterials == null)
        {
            return;
        }

        if (!isAvailable)
        {
            RestoreEmission();
            return;
        }

        float pulse = Mathf.Lerp(minEmission, maxEmission, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
        Color emissionColor = pulseColor * pulse;

        for (int rendererIndex = 0; rendererIndex < runtimeMaterials.Length; rendererIndex++)
        {
            Material[] materials = runtimeMaterials[rendererIndex];

            if (materials == null)
            {
                continue;
            }

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];

                if (material == null || !material.HasProperty(EmissionColorId))
                {
                    continue;
                }

                material.EnableKeyword("_EMISSION");
                material.SetColor(EmissionColorId, emissionColor);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
        }
    }

    private void UpdateHint(bool isAvailable)
    {
        if (hintText == null || playerCamera == null)
        {
            return;
        }

        Bounds statueBounds = GetStatueBounds();
        float range = Mathf.Max(0f, hintRange);
        Vector3 closestPoint = statueBounds.ClosestPoint(playerCamera.position);
        bool isInRange = Vector3.Distance(playerCamera.position, closestPoint) <= range;
        bool shouldShow = isAvailable && isInRange;

        SetHintVisible(shouldShow);

        if (!shouldShow)
        {
            return;
        }

        Transform hintTransform = hintText.transform;
        hintTransform.position = new Vector3(statueBounds.center.x, statueBounds.max.y, statueBounds.center.z) + hintWorldOffset;
        Vector3 lookDirection = hintTransform.position - playerCamera.position;

        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            hintTransform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
        }

        SetWorldScale(hintTransform, Vector3.one * Mathf.Max(0.001f, hintWorldScale));
        UpdateBackgroundTransform(hintTransform.position, hintTransform.rotation);
    }

    private Bounds GetStatueBounds()
    {
        bool hasBounds = false;
        Bounds combinedBounds = new Bounds(transform.position, Vector3.zero);

        if (renderers == null)
        {
            return combinedBounds;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer currentRenderer = renderers[i];

            if (currentRenderer == null || IsHintRenderer(currentRenderer) || !currentRenderer.enabled || !currentRenderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (!hasBounds)
            {
                combinedBounds = currentRenderer.bounds;
                hasBounds = true;
            }
            else
            {
                combinedBounds.Encapsulate(currentRenderer.bounds);
            }
        }

        return combinedBounds;
    }

    private bool IsHintRenderer(Renderer currentRenderer)
    {
        return currentRenderer == backgroundRenderer
            || (hintText != null && currentRenderer.transform.IsChildOf(hintText.transform));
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

    private void RestoreEmission()
    {
        if (runtimeMaterials == null)
        {
            CacheRuntimeMaterials();
        }

        if (runtimeMaterials == null)
        {
            return;
        }

        for (int rendererIndex = 0; rendererIndex < runtimeMaterials.Length; rendererIndex++)
        {
            Material[] materials = runtimeMaterials[rendererIndex];

            if (materials == null)
            {
                continue;
            }

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];

                if (material == null || !material.HasProperty(EmissionColorId))
                {
                    continue;
                }

                material.SetColor(EmissionColorId, originalEmissionColors[rendererIndex][materialIndex]);
                material.globalIlluminationFlags = originalGlobalIlluminationFlags[rendererIndex][materialIndex];

                if (originalEmissionKeywords[rendererIndex][materialIndex])
                {
                    material.EnableKeyword("_EMISSION");
                }
                else
                {
                    material.DisableKeyword("_EMISSION");
                }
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
