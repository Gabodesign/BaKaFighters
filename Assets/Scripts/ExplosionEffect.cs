using UnityEngine;

/// <summary>
/// Esplosione a particelle creata da codice: non servono prefab né materiali.
/// Uso: ExplosionEffect.Play(posizione, colore, dimensione);
/// Le particelle sono quadratini (stile pixel art) che partono dal centro, rallentano, si rimpiccioliscono e svaniscono.
/// </summary>
public static class ExplosionEffect
{
    private static Material particleMaterial;
    // Sorting layer su cui disegnare le particelle (uno di quelli di Project Settings > Tags and Layers)
    private const string SortingLayerName = "Enemy";

    /// <param name="position">Dove far esplodere.</param>
    /// <param name="color">Colore principale delle scintille.</param>
    /// <param name="size">Moltiplicatore di grandezza (1 = nemico normale, 2-3 = grosso).</param>
    /// <param name="sprite">Immagine di ogni particella. Se è null si usa un cerchietto morbido.</param>
    public static void Play(Vector3 position, Color color, float size = 1f, Sprite sprite = null)
    {
        if (sprite == null) sprite = GetDefaultSprite();

        GameObject go = new GameObject("ExplosionEffect");
        go.transform.position = position;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        // AddComponent lo fa partire con i valori predefiniti: lo fermiamo prima di configurarlo
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // --- Parametri principali ---
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f * size, 6f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(0.2f * size, 0.5f * size);   // la camera è alta 18 unità: serve una misura generosa
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;   // restano dove sono nate anche se il nemico sparisce
        main.stopAction = ParticleSystemStopAction.Destroy;           // si cancella da solo a fine effetto
        main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, 0.7f));

        // --- Un solo scoppio di particelle all'istante 0 ---
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(14 * size), (short)Mathf.RoundToInt(22 * size))
        });

        // --- Partono da un cerchietto al centro e vanno in tutte le direzioni ---
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.1f * size;

        // --- Rallentano mentre si allontanano ---
        var velocity = ps.limitVelocityOverLifetime;
        velocity.enabled = true;
        velocity.dampen = 0.15f;
        velocity.limit = 0.5f;

        // --- Si rimpiccioliscono ---
        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        // --- Svaniscono (alpha da 1 a 0) ---
        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        colorOverLife.color = fade;

        // --- Immagine delle particelle: ogni particella usa lo sprite scelto ---
        var sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Sprites;
        sheet.AddSprite(sprite);

        // --- Aspetto: sopra agli sprite del livello ---
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = GetMaterial();
        // "Default" è il sorting layer più basso del progetto: le particelle finivano dietro a sfondo e terreno
        renderer.sortingLayerName = SortingLayerName;
        renderer.sortingOrder = 50;

        ps.Play();
    }

    private static Sprite defaultSprite;

    // Cerchietto bianco con bordo sfumato, creato da codice: sostituisce i quadrati quando non c'è uno sprite scelto
    private static Sprite GetDefaultSprite()
    {
        if (defaultSprite != null) return defaultSprite;

        const int res = 32;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float center = (res - 1) * 0.5f;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center; // 0 centro, 1 bordo
                float alpha = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha));
            }
        }
        tex.Apply();

        // pixelsPerUnit = res: lo sprite misura 1 unità, così startSize è la misura reale
        defaultSprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
        return defaultSprite;
    }

    // Materiale semplice condiviso da tutte le esplosioni (lo shader Sprites/Default è sempre incluso nella build)
    private static Material GetMaterial()
    {
        if (particleMaterial == null)
            particleMaterial = new Material(Shader.Find("Sprites/Default"));
        return particleMaterial;
    }
}
