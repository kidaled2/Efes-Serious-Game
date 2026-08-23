using UnityEngine;
using UnityEngine.VFX;

[DisallowMultipleComponent]
public class ArchaeologyDigSite : MonoBehaviour
{
    [Header("Dig")]
    [SerializeField] private GameObject[] dirtLayers = new GameObject[3];
    [SerializeField] private int requiredDigCount = 3;
    [SerializeField] private string promptText = "E to dig";

    [Header("Dig VFX Graph")]
    [SerializeField] private VisualEffectAsset digImpactVfx;
    [SerializeField, Min(0.1f)] private float digImpactVfxLifetime = 1.25f;
    [SerializeField, Min(0.25f)] private float digImpactVfxSpacing = 0.9f;
    [SerializeField, Min(0f)] private float digImpactEdgePadding = 0.2f;

    [Header("Reveal")]
    [SerializeField] private GameObject revealObject;
    [SerializeField] private ParticleSystem revealParticles;
    [SerializeField] private bool deactivateRevealObjectOnStart = true;
    [SerializeField] private bool createFallbackRevealParticles = true;

    [Header("Fallback Particles")]
    [SerializeField] private Color fallbackDustColor = new Color(0.55f, 0.42f, 0.26f, 0.75f);
    [SerializeField] private int fallbackParticleCount = 36;
    [SerializeField] private float fallbackParticleLifetime = 0.8f;
    [SerializeField] private Material fallbackParticleMaterial;

    private int digCount;
    private bool revealed;

    public bool CanDig => !revealed && digCount < DigCountLimit;
    public string PromptText => promptText;

    private int DigCountLimit => Mathf.Max(1, requiredDigCount);

    private void Awake()
    {
        if (deactivateRevealObjectOnStart && revealObject != null && !revealed)
        {
            revealObject.SetActive(false);
        }
    }

    public bool DigOnce()
    {
        if (!CanDig)
        {
            return false;
        }

        Bounds digEffectBounds = GetCurrentDirtLayerBounds();
        HideCurrentDirtLayer();
        digCount++;
        PlayDigVfx(digEffectBounds);

        if (digCount >= DigCountLimit)
        {
            Reveal();
        }

        return true;
    }

    private void PlayDigVfx(Bounds dirtBounds)
    {
        if (digImpactVfx == null)
        {
            return;
        }

        GameObject effectRoot = new GameObject("DigImpactVFX_Runtime");
        effectRoot.transform.position = dirtBounds.center + Vector3.up * 0.03f;

        float spacing = Mathf.Max(0.25f, digImpactVfxSpacing);
        float width = Mathf.Max(0f, dirtBounds.size.x - digImpactEdgePadding * 2f);
        float depth = Mathf.Max(0f, dirtBounds.size.z - digImpactEdgePadding * 2f);
        int columns = Mathf.Clamp(Mathf.CeilToInt(width / spacing), 1, 6);
        int rows = Mathf.Clamp(Mathf.CeilToInt(depth / spacing), 1, 6);

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject emitter = new GameObject($"DustEmitter_{column}_{row}");
                emitter.transform.SetParent(effectRoot.transform, false);
                emitter.transform.localPosition = new Vector3(
                    GetGridOffset(column, columns, width),
                    0f,
                    GetGridOffset(row, rows, depth));

                VisualEffect visualEffect = emitter.AddComponent<VisualEffect>();
                visualEffect.visualEffectAsset = digImpactVfx;
                visualEffect.playRate = 1.35f;
                visualEffect.Reinit();
                visualEffect.Play();
            }
        }

        Destroy(effectRoot, Mathf.Max(0.1f, digImpactVfxLifetime));
    }

    private static float GetGridOffset(int index, int count, float size)
    {
        if (count <= 1)
        {
            return 0f;
        }

        return Mathf.Lerp(-size * 0.5f, size * 0.5f, index / (count - 1f));
    }

    public bool CanDigFromCollider(Collider targetCollider)
    {
        if (!CanDig || targetCollider == null)
        {
            return false;
        }

        GameObject currentLayer = GetCurrentDirtLayer();
        if (currentLayer == null)
        {
            return targetCollider.GetComponentInParent<ArchaeologyDigSite>() == this;
        }

        Transform hitTransform = targetCollider.transform;
        return hitTransform == currentLayer.transform || hitTransform.IsChildOf(currentLayer.transform);
    }

    private void HideCurrentDirtLayer()
    {
        GameObject dirtLayer = GetCurrentDirtLayer();

        if (dirtLayer != null)
        {
            dirtLayer.SetActive(false);
        }
    }

    private GameObject GetCurrentDirtLayer()
    {
        if (dirtLayers == null || dirtLayers.Length == 0)
        {
            return null;
        }

        int layerIndex = Mathf.Min(digCount, dirtLayers.Length - 1);
        return dirtLayers[layerIndex];
    }

    private void Reveal()
    {
        if (revealed)
        {
            return;
        }

        revealed = true;

        if (revealObject != null)
        {
            revealObject.SetActive(true);
        }

        PlayRevealParticles();
    }

    private void PlayRevealParticles()
    {
        if (revealParticles != null)
        {
            revealParticles.transform.position = GetRevealPosition();
            revealParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            revealParticles.Play();
            return;
        }

        if (!createFallbackRevealParticles)
        {
            return;
        }

        GameObject effect = new GameObject("RevealDustParticles_Runtime");
        effect.transform.position = GetRevealPosition();

        ParticleSystem particleSystem = effect.AddComponent<ParticleSystem>();
        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ConfigureFallbackParticles(
            particleSystem,
            0.6f,
            fallbackParticleLifetime,
            1.4f,
            0.22f,
            fallbackParticleCount,
            0.45f);
        particleSystem.Play();

        Destroy(effect, fallbackParticleLifetime + 1f);
    }

    private void ConfigureFallbackParticles(
        ParticleSystem particleSystem,
        float duration,
        float lifetime,
        float speed,
        float size,
        int particleCount,
        float radius)
    {
        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particleSystem.main;
        main.playOnAwake = false;
        main.duration = Mathf.Max(0.1f, duration);
        main.loop = false;
        main.startLifetime = Mathf.Max(0.1f, lifetime);
        main.startSpeed = Mathf.Max(0.01f, speed);
        main.startSize = Mathf.Max(0.01f, size);
        main.startColor = fallbackDustColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)Mathf.Max(1, particleCount))
        });

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = Mathf.Max(0.01f, radius);

        ParticleSystemRenderer particleRenderer = particleSystem.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        particleRenderer.sharedMaterial = GetFallbackParticleMaterial();
    }

    private Material GetFallbackParticleMaterial()
    {
        if (fallbackParticleMaterial != null)
        {
            return fallbackParticleMaterial;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

        if (shader == null)
        {
            shader = Shader.Find("Particles/Standard Unlit");
        }

        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        }

        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader == null)
        {
            return null;
        }

        Material material = new Material(shader)
        {
            name = "Runtime_DigDustParticleMaterial"
        };

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", fallbackDustColor);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", fallbackDustColor);
        }

        if (material.HasProperty("_TintColor"))
        {
            material.SetColor("_TintColor", fallbackDustColor);
        }

        fallbackParticleMaterial = material;
        return fallbackParticleMaterial;
    }

    private Bounds GetCurrentDirtLayerBounds()
    {
        GameObject currentLayer = GetCurrentDirtLayer();
        if (currentLayer == null)
        {
            return new Bounds(transform.position, Vector3.one);
        }

        Renderer[] renderers = currentLayer.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            return new Bounds(currentLayer.transform.position, Vector3.one);
        }

        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }

    private Vector3 GetRevealPosition()
    {
        if (revealObject == null)
        {
            return transform.position;
        }

        Renderer[] renderers = revealObject.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            return revealObject.transform.position;
        }

        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds.center;
    }
}
