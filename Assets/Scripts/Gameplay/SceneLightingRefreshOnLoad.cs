using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public class SceneLightingRefreshOnLoad : MonoBehaviour
{
    [SerializeField] private Light sunLight;
    [SerializeField] private int refreshFrameCount = 4;

    private Coroutine refreshRoutine;

    private void OnEnable()
    {
        RefreshLighting();

        if (refreshRoutine != null)
        {
            StopCoroutine(refreshRoutine);
        }

        refreshRoutine = StartCoroutine(RefreshOverNextFrames());
    }

    private IEnumerator RefreshOverNextFrames()
    {
        int frameCount = Mathf.Max(1, refreshFrameCount);

        for (int i = 0; i < frameCount; i++)
        {
            yield return null;
            RefreshLighting();
        }

        refreshRoutine = null;
    }

    private void RefreshLighting()
    {
        if (sunLight == null)
        {
            sunLight = FindDirectionalLight();
        }

        if (sunLight != null)
        {
            RenderSettings.sun = sunLight;
        }

        RenderSettings.ambientMode = AmbientMode.Skybox;
        DynamicGI.UpdateEnvironment();
    }

    private static Light FindDirectionalLight()
    {
        Light[] lights = FindObjectsOfType<Light>(true);

        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] != null && lights[i].type == LightType.Directional)
            {
                return lights[i];
            }
        }

        return null;
    }
}
