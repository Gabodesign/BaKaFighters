using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Kiai: onda d'urto che parte piccola dal player e si allarga fino a coprire lo schermo.
/// Il particle system viene costruito da codice (nessun prefab da creare): regola i valori da qui.
/// Mentre l'onda si allarga fa danno a tutti i nemici visibili che tocca e cancella i proiettili nemici.
/// Lo attiva PlayerController.TryUseKiai quando la barra Ki è piena.
/// </summary>
public class KiaiWave : MonoBehaviour
{
    [Header("Onda")]
    [Tooltip("Secondi che l'onda impiega per allargarsi fino in fondo")]
    [SerializeField] private float duration = 1.2f;
    [Tooltip("Raggio finale in unità: deve coprire tutto lo schermo dal punto in cui parte il player")]
    [SerializeField] private float maxRadius = 22f;
    [SerializeField] private Color color = new Color(1f, 0.95f, 0.5f, 1f);
    [SerializeField] private string sortingLayer = "Foreground";
    [SerializeField] private int sortingOrder = 100;

    [Header("Particle System (facoltativo)")]
    [Tooltip("Prefab con il tuo Particle System dell'onda. Vuoto = onda di riserva creata da codice. " +
             "Il raggio che raggiunge deve corrispondere a Max Radius, che decide dove fa danno.")]
    [SerializeField] private ParticleSystem wavePrefab;

    [Header("Effetto sul gioco")]
    [Tooltip("Danno dato una volta sola a ogni nemico toccato dall'onda")]
    [SerializeField] private float damage = 50f;
    [Tooltip("Colpisce solo i nemici dentro lo schermo (quelli lontani fuori camera si salvano)")]
    [SerializeField] private bool onlyOnScreen = true;
    [SerializeField] private bool destroyEnemyBullets = true;

    // Forma dell'allargamento: parte veloce e rallenta, come un'onda d'urto
    private readonly AnimationCurve sizeCurve = new AnimationCurve(
        new Keyframe(0f, 0.02f), new Keyframe(0.15f, 0.45f), new Keyframe(0.4f, 0.75f), new Keyframe(1f, 1f));

    // Il cerchio disegnato nella texture sta all'88% del raggio del quadrato: il danno segue il cerchio visibile
    private const float RingRadiusFactor = 0.88f;

    private ParticleSystem wave;

    public bool IsActive { get; private set; }

    public void Fire(Vector3 origin)
    {
        if (IsActive) return;
        StartCoroutine(Run(origin));
    }

    private IEnumerator Run(Vector3 origin)
    {
        IsActive = true;

        if (wave == null)
            wave = wavePrefab != null ? Instantiate(wavePrefab) : BuildWave();
        wave.transform.position = new Vector3(origin.x, origin.y, 0f);
        wave.Clear();
        wave.Play();

        var alreadyHit = new HashSet<Enemy>();
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float radius = maxRadius * RingRadiusFactor * sizeCurve.Evaluate(Mathf.Clamp01(t / duration));
            HitInside(origin, radius, alreadyHit);
            yield return null;
        }

        IsActive = false;
    }

    private void HitInside(Vector3 origin, float radius, HashSet<Enemy> alreadyHit)
    {
        Collider2D[] found = Physics2D.OverlapCircleAll(origin, radius);
        Camera cam = onlyOnScreen ? Camera.main : null;

        for (int i = 0; i < found.Length; i++)
        {
            Collider2D c = found[i];
            if (c == null) continue;

            if (destroyEnemyBullets && (c.CompareTag("BulletEnemy")))
            {
                Destroy(c.attachedRigidbody != null ? c.attachedRigidbody.gameObject : c.gameObject);
                continue;
            }

            Enemy enemy = c.GetComponentInParent<Enemy>();
            if (enemy == null || alreadyHit.Contains(enemy)) continue;

            if (cam != null)
            {
                Vector3 v = cam.WorldToViewportPoint(enemy.transform.position);
                if (v.x < -0.05f || v.x > 1.05f || v.y < -0.05f || v.y > 1.05f) continue;
            }

            alreadyHit.Add(enemy);
            enemy.TakeDamage(damage);
        }
    }

    private ParticleSystem BuildWave()
    {
        GameObject go = new GameObject("KiaiWave");
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = duration;
        main.startSpeed = 0f;
        main.startSize = maxRadius * 2f;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 4;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

        var shape = ps.shape;
        shape.enabled = false;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = fade;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingLayerName = sortingLayer;
        renderer.sortingOrder = sortingOrder;
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.mainTexture = BuildRingTexture();
        renderer.material = mat;

        return ps;
    }

    // Anello sfumato con un leggero alone interno, disegnato da codice
    private static Texture2D BuildRingTexture()
    {
        const int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                float ring = Mathf.Exp(-Mathf.Pow((r - RingRadiusFactor) / 0.06f, 2f));
                float glow = r < RingRadiusFactor ? 0.15f * Mathf.InverseLerp(0f, RingRadiusFactor, r) : 0f;
                float a = r > 1f ? 0f : Mathf.Clamp01(ring + glow);
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private void OnDestroy()
    {
        if (wave != null) Destroy(wave.gameObject);
    }
}
