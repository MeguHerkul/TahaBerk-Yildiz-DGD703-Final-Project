using UnityEngine;

/// <summary>
/// Small "game feel" effects other scripts can call:
/// Sparkle (coins, stars, checkpoints, getting hurt), DustRing (hard landings, jump pads) and Shake (camera).
/// The particle systems are built in code so no prefabs are needed; they use the run dust material.
/// </summary>
public class Juice : MonoBehaviour
{
    public static Juice Instance { get; private set; }

    /// <summary>Added to the camera position by ThirdPersonCamera.</summary>
    public static Vector3 CameraOffset { get; private set; }

    [SerializeField] private Material particleMaterial;
    [SerializeField] private float shakeFade = 1.6f;    // how fast a shake fades (per second)
    [SerializeField] private float shakeSize = 0.45f;   // metres at full shake

    private ParticleSystem sparkles, dust;
    private float trauma;   // 0..1, shake strength

    private void Awake()
    {
        Instance = this;
        CameraOffset = Vector3.zero;
        sparkles = Build("Sparkles", false);
        dust = Build("DustRing", true);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        CameraOffset = Vector3.zero;
    }

    private ParticleSystem Build(string name, bool ring)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 400;
        main.startLifetime = ring ? new ParticleSystem.MinMaxCurve(0.35f, 0.55f) : new ParticleSystem.MinMaxCurve(0.45f, 0.8f);
        main.startSpeed = ring ? new ParticleSystem.MinMaxCurve(2f, 3.2f) : new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
        main.gravityModifier = ring ? -0.05f : 0.35f;

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        if (ring)
        {
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.3f;
            shape.radiusThickness = 0f;
            shape.rotation = new Vector3(-90f, 0f, 0f);   // flat on the ground
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
        }

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = ring
            ? new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f)))
            : new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

        var color = ps.colorOverLifetime;
        color.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = g;

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.dampen = ring ? 0.12f : 0.08f;
        limit.limit = 0f;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = particleMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return ps;
    }

    /// <summary>Burst of little glowing bits flying out.</summary>
    public void Sparkle(Vector3 at, Color color, int count, float scale = 1f, float whiten = 0.5f)
    {
        var p = new ParticleSystem.EmitParams { position = at, applyShapeToPosition = true };
        for (int i = 0; i < count; i++)
        {
            p.startColor = Color.Lerp(color, Color.white, Random.value * whiten);
            p.startSize = Random.Range(0.22f, 0.42f) * scale;
            sparkles.Emit(p, 1);
        }
    }

    /// <summary>Ring of dust pushed out along the ground. strength 0..1.</summary>
    public void DustRing(Vector3 at, float strength)
    {
        strength = Mathf.Clamp01(strength);
        var p = new ParticleSystem.EmitParams { position = at + Vector3.up * 0.05f, applyShapeToPosition = true };
        int count = Mathf.RoundToInt(Mathf.Lerp(10f, 24f, strength));
        for (int i = 0; i < count; i++)
        {
            p.startColor = new Color(0.95f, 0.93f, 0.88f, 0.85f);
            p.startSize = Random.Range(0.22f, 0.4f) * Mathf.Lerp(0.8f, 1.3f, strength);
            dust.Emit(p, 1);
        }
    }

    /// <summary>Camera shake. amount 0..1 (adds up, fades out quickly).</summary>
    public void Shake(float amount)
    {
        trauma = Mathf.Clamp01(trauma + amount);
    }

    private void LateUpdate()
    {
        if (trauma <= 0f) { CameraOffset = Vector3.zero; return; }
        trauma = Mathf.Max(0f, trauma - shakeFade * Time.deltaTime);
        float s = trauma * shakeSize;
        float t = Time.time * 25f;
        CameraOffset = new Vector3(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f, Mathf.PerlinNoise(t, t) - 0.5f) * 2f * s;
    }
}
