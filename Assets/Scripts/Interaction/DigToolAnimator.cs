using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class DigToolAnimator : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField, Min(0.1f)] private float swingDuration = 0.55f;
    [SerializeField, Range(0.1f, 0.9f)] private float impactNormalizedTime = 0.62f;

    [Header("First Person Tool")]
    [SerializeField] private Transform toolRoot;
    [SerializeField] private Vector3 restingPosition = new Vector3(0.42f, -0.48f, 0.72f);
    [SerializeField] private Vector3 restingEuler = new Vector3(18f, -18f, -8f);
    [SerializeField] private Vector3 raisedEuler = new Vector3(-58f, -8f, 18f);
    [SerializeField] private Vector3 impactEuler = new Vector3(52f, -24f, -18f);

    private Coroutine swingRoutine;
    private bool isSwinging;

    public bool IsSwinging => isSwinging;

    private void Awake()
    {
        EnsureToolVisual();
        SetToolPose(restingEuler);
        toolRoot.gameObject.SetActive(false);
    }

    public bool PlaySwing(Action onImpact)
    {
        if (isSwinging)
        {
            return false;
        }

        EnsureToolVisual();
        swingRoutine = StartCoroutine(SwingRoutine(onImpact));
        return true;
    }

    private IEnumerator SwingRoutine(Action onImpact)
    {
        isSwinging = true;
        toolRoot.gameObject.SetActive(true);

        float duration = Mathf.Max(0.1f, swingDuration);
        float impactTime = Mathf.Clamp01(impactNormalizedTime);
        float windupEndTime = impactTime * 0.55f;
        bool impactTriggered = false;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            float normalized = Mathf.Clamp01(elapsed / duration);

            if (normalized < windupEndTime)
            {
                float windupT = Mathf.SmoothStep(0f, 1f, normalized / windupEndTime);
                SetToolPose(Vector3.Lerp(restingEuler, raisedEuler, windupT));
            }
            else if (normalized < impactTime)
            {
                float strikeT = Mathf.SmoothStep(
                    0f,
                    1f,
                    (normalized - windupEndTime) / (impactTime - windupEndTime));
                SetToolPose(Vector3.Lerp(raisedEuler, impactEuler, strikeT));
            }
            else
            {
                if (!impactTriggered)
                {
                    impactTriggered = true;
                    onImpact?.Invoke();
                }

                float recoveryT = Mathf.SmoothStep(0f, 1f, (normalized - impactTime) / (1f - impactTime));
                SetToolPose(Vector3.Lerp(impactEuler, restingEuler, recoveryT));
            }

            yield return null;
        }

        if (!impactTriggered)
        {
            onImpact?.Invoke();
        }

        SetToolPose(restingEuler);
        toolRoot.gameObject.SetActive(false);
        isSwinging = false;
        swingRoutine = null;
    }

    private void SetToolPose(Vector3 euler)
    {
        toolRoot.localPosition = restingPosition;
        toolRoot.localRotation = Quaternion.Euler(euler);
    }

    private void EnsureToolVisual()
    {
        if (toolRoot != null)
        {
            return;
        }

        Camera playerCamera = GetComponentInChildren<Camera>();
        Transform parent = playerCamera != null ? playerCamera.transform : transform;

        GameObject root = new GameObject("DigPickaxe_ViewModel");
        root.transform.SetParent(parent, false);
        toolRoot = root.transform;

        Material handleMaterial = CreateMaterial("DigPickaxe_Handle", new Color(0.24f, 0.11f, 0.045f));
        Material metalMaterial = CreateMaterial("DigPickaxe_Metal", new Color(0.24f, 0.28f, 0.30f));

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.name = "Handle";
        handle.transform.SetParent(toolRoot, false);
        handle.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        handle.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
        handle.transform.localScale = new Vector3(0.035f, 0.42f, 0.035f);
        ConfigurePart(handle, handleMaterial);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "Head";
        head.transform.SetParent(toolRoot, false);
        head.transform.localPosition = new Vector3(-0.085f, 0.43f, 0f);
        head.transform.localRotation = Quaternion.Euler(0f, 0f, -6f);
        head.transform.localScale = new Vector3(0.30f, 0.075f, 0.075f);
        ConfigurePart(head, metalMaterial);
    }

    private static void ConfigurePart(GameObject part, Material material)
    {
        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private static Material CreateMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader)
        {
            name = materialName,
            color = color
        };

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        return material;
    }
}
