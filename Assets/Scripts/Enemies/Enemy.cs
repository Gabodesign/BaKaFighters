using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected EnemyData data;

    // Lo stato del nemico specifico in scena sta qui!
    protected float currentHealth;
    protected HitEffect hitDamage;
    protected IEnemyMovement movement;
    [SerializeField] public bool isNormalized = true;

    [Header("Esplosione alla morte")]
    [Tooltip("Prefab con un Particle System (vedi guida). Vuoto = esplosione di riserva creata da codice.")]
    [SerializeField] private ParticleSystem explosionPrefab;
    [Tooltip("Ingrandisce o rimpicciolisce l'esplosione")]
    [SerializeField] private float explosionSize = 1f;
    private Transform playerTransform;
    private Rigidbody2D rb;
    // Se il player non esiste ancora (o è morto) si ritenta la ricerca invece di andare in errore
    public Transform PlayerTransform
    {
        get
        {
            if (playerTransform == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) playerTransform = playerObject.transform;
            }
            return playerTransform;
        }
    }
    public Rigidbody2D Rb => rb;
    public float DistanceToPlayer => PlayerTransform != null
        ? (transform.position - PlayerTransform.position).sqrMagnitude
        : float.MaxValue;
    public bool CanShoot
    {
        get { return data != null && data.canShoot; }
    }
    public float SpeedMultiplier { get; set; } = 1f;
    public GameObject BulletPrefab
    {
        get { return data.bulletPrefab; }
    }

    public float MoveSpeed
    {
        get { return data.moveSpeed; }
    }

    public enum DIRECTION
    {
        Forward,
        Backward,
        Top,
        Bottom
    }

    public DIRECTION dir = DIRECTION.Forward;
    // Statistiche del punteggio finale. Le ondate e il boss le cambiano per i nemici che creano
    /// <summary>Se true il nemico entra nel totale su cui si calcola la percentuale di uccisioni.</summary>
    public bool CountTowardsTotal { get; set; } = true;
    /// <summary>Se true, quando il giocatore lo uccide conta come uccisione.</summary>
    public bool CountKill { get; set; } = true;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Il componente lo salviamo sul MonoBehaviour, non nel Data
        hitDamage = GetComponent<HitEffect>();
        if(data != null && data.canMove)
        {
            movement = GetComponent<IEnemyMovement>();
        }
    }

    public virtual void Start()
    {
        // Inizializziamo la vita corrente del singolo nemico con la massima del data
        currentHealth = data.maxHealth;
        // Si registra nel totale, a meno che sia un nemico già eliminato in un salvataggio (sparisce da solo)
        bool alreadyDestroyed = TryGetComponent(out SaveableObject saveable) && GameManager.Instance != null
                                && GameManager.Instance.IsDestroyed(saveable.Id);
        if (CountTowardsTotal && !alreadyDestroyed && GameManager.Instance != null)
            GameManager.Instance.RegisterEnemySpawn();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("DestroyEnemy"))
        {
            if (TryGetComponent(out WaveEnemy waveEnemy)) waveEnemy.MarkEscape();
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Bullet"))
        {
            // Nota: Assicurati che Projectile2D esista e abbia .damage
            if (collision.gameObject.TryGetComponent(out Projectile2D projectile))
                TakeDamage(projectile.damage);
        }

        if (collision.gameObject.CompareTag("Player") && data.useTouchDamage)
        {
            var player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(data.touchDamage);
                if(movement is KamikazeMovement)
                {

                    if (TryGetComponent(out SaveableObject saveable)) saveable.MarkDestroyed();
                    SpawnExplosion();
                    Destroy(gameObject);
                }
            }
        }
    }

    // Mette in scena l'esplosione: il prefab del Particle System, oppure quella di riserva
    private void SpawnExplosion()
    {
        if (explosionPrefab != null)
        {
            ParticleSystem fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            fx.transform.localScale *= explosionSize;
            fx.Play();
            // Si cancella da sola quando ha finito (anche se nel prefab manca "Stop Action: Destroy")
            Destroy(fx.gameObject, fx.main.duration + fx.main.startLifetime.constantMax);
        }
        else
        {
            ExplosionEffect.Play(transform.position, new Color(1f, 0.55f, 0.1f, 1f), explosionSize);
        }
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (hitDamage != null)
        {
            hitDamage.FlashOnce(data.colorDamage, hitDamage.defaultDuration);
        }

        if (currentHealth <= 0)
        {
            // Accedi a scoreValue tramite "data"
            GameManager.Instance.AddPoint(data.scoreValue);

            if (CountKill)
            {
                GameManager.Instance.RegisterKill();
                if (PlayerController.Instance != null) PlayerController.Instance.AddKi(data.KiPoint);
            }
                if (TryGetComponent(out SaveableObject saveable)) saveable.MarkDestroyed();
            SpawnExplosion();
            AudioManager.instance.PlaySFX(AudioManager.instance.explosionEnemy);
            Destroy(gameObject);
        }
    }
}