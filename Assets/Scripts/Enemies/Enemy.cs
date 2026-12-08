using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected EnemyData data;

    // Lo stato del nemico specifico in scena sta qui!
    protected float currentHealth;
    protected HitEffect hitDamage;
    protected IEnemyMovement movement;
    [SerializeField] public bool isNormalized = true;
    private Transform playerTransform;
    private Rigidbody2D rb;
    public Transform PlayerTransform => playerTransform;
    public Rigidbody2D Rb => rb;
    public float DistanceToPlayer => (transform.position - playerTransform.position).sqrMagnitude;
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
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        playerTransform = playerObject.transform;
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
                    Destroy(gameObject);
                }
            }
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
            if (TryGetComponent(out SaveableObject saveable)) saveable.MarkDestroyed();
            Destroy(gameObject);
        }
    }
}