using UnityEngine;

[DisallowMultipleComponent]
public class ArchaeologyDigSite : MonoBehaviour
{
    [Header("Dig")]
    [SerializeField] private GameObject[] dirtLayers = new GameObject[3];
    [SerializeField] private int requiredDigCount = 3;
    [SerializeField] private string promptText = "E to dig";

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

        HideCurrentDirtLayer();
        digCount++;

        if (digCount >= DigCountLimit)
        {
            Reveal();
        }

        return true;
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
        ConfigureFallbackParticles(particleSystem);
        particleSystem.Play();

        Destroy(effect, fallbackParticleLifetime + 1f);
    }

    private void ConfigureFallbackParticles(ParticleSystem particleSystem)
    {
        ParticleSystem.MainModule main = particleSystem.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = Mathf.Max(0.1f, fallbackParticleLifetime);
        main.startSpeed = 1.4f;
        main.startSize = 0.22f;
        main.startColor = fallbackDustColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)Mathf.Max(1, fallbackParticleCount))
        });

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.45f;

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
