using Spine.Unity;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    
    [Header("Movement Settings")]            // Sezione per i parametri di movimento
    public float moveSpeed = 5f;
    [SerializeField] private Vector2 limitX = new Vector2(-8f, 10f);   // limiti orizzontali del player
    [SerializeField] private Vector2 limitY = new Vector2(-7f, 7f);    // limiti verticali del player

    [Header("Spine character")]              // Sezione per riferimenti legati al personaggio Spine
    private SkeletonAnimation skeletonAnimation;
    [SerializeField] private string[] flyAnimations = new string[5];
    [SerializeField] private string[] shotAnimations = new string[3];
    private string currentAnim;                    
    private Vector2 moveInput;                   
    public bool isShooting = false;
    public Color colorDamage = new Color(1f, 0f, 0f, 1f);
    public Color colorHealth = new Color(0f, 1f, 0f, 1f);
    public Color colorShield = new Color(0.3f, 0.7f, 1f, 1f);
    public Color colorKi = new Color(1f, 0.9f, 0.3f, 1f);
    [Header("Component Player Health")]   
    [SerializeField] public float health;    
    [SerializeField] public float maxHealth;
    [Header("Component Player Shield")]   
    [SerializeField] public float shield;    
    [SerializeField] public float maxShield; 
    [Header("Component Player Ki")]       
    [SerializeField] public float ki;        
    [SerializeField] public float maxKi;

    [Header("Weapon Controller")]
    [SerializeField] private WeaponController weaponController;


    [Header("Effetto")]
    [SerializeField] protected HitEffect hitEffect;
    private bool isDead;
    private BulletArm bulletArm;
    private Rigidbody2D rb;
    private KiaiWave kiai;
    public static PlayerController Instance { get; private set; }



    private void Awake()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        hitEffect = GetComponent<HitEffect>();
        weaponController = GetComponent<WeaponController>();

        Instance = this;

        kiai = GetComponent<KiaiWave>();
        if (kiai == null) kiai = gameObject.AddComponent<KiaiWave>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private bool inputSubscribed;

    // Se l'InputManager non esiste ancora in OnEnable si riprova in Start
    private void SubscribeInput()
    {
        if (inputSubscribed) return;
        if (InputManager.Instance != null && InputManager.Instance.controls != null && weaponController != null)
        {
            InputManager.Instance.OnMove += HandleMoveInput;
            InputManager.Instance.OnFire += weaponController.ShotPressed;
            InputManager.Instance.OnFireCanceled += weaponController.ShotReleased;
            InputManager.Instance.OnKiai += TryUseKiai;
            inputSubscribed = true;
        }
    }

    private void OnEnable()
    {
        SubscribeInput();
    }
    private void OnDisable()
    {
        if (!inputSubscribed) return;
        if (InputManager.Instance != null && weaponController != null)
        {
            InputManager.Instance.OnMove -= HandleMoveInput;
            InputManager.Instance.OnFire -= weaponController.ShotPressed;
            InputManager.Instance.OnFireCanceled -= weaponController.ShotReleased;
            InputManager.Instance.OnKiai -= TryUseKiai;
        }
        inputSubscribed = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SubscribeInput();
        bulletArm = GetComponent<BulletArm>();
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        currentAnim = flyAnimations[0];
        // Se stiamo caricando una partita usiamo i dati salvati al posto dei valori iniziali
        if (GameManager.Instance != null && GameManager.Instance.TryGetLoadedState(out SaveData loaded))
        {
            transform.position = loaded.PosPlayer;
            health = loaded.FullHealthOnLoad ? maxHealth : loaded.Health; ;
            shield = loaded.Shield;
            ki = loaded.Ki;
        }

        if (UIController.Instance != null)
        {
            UIController.Instance.UpdateHealthSlider(health, maxHealth, true);
            UIController.Instance.UpdateShieldSlider(shield, maxShield, true);
            UIController.Instance.UpdateKiSlider(ki, maxKi, true);
        }
        else
        {
            Debug.LogWarning("PlayerController: UIController non trovato, le barre non vengono aggiornate.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(currentAnim != null)
        {
            PlayerAnimation();
        }
        CalculateMovement();



    }

    private void FixedUpdate()
    {
        float speed = moveSpeed;
        rb.linearVelocity = moveInput * speed;
    }

    void PlayerAnimation()
    {
        string baseAnim = flyAnimations[0];
        if (moveInput.magnitude > 0.1f)
        {
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                baseAnim = moveInput.x > 0 ? flyAnimations[4] : flyAnimations[3];
            }
            else
            {
                baseAnim = moveInput.y > 0 ? flyAnimations[1] : flyAnimations[2];
            }
        }

        if (isShooting)
        {
            if (moveInput.x < -0.5f)
            {
                SetAnimation(currentAnim = shotAnimations[1], true);
            }
            else if(moveInput.x > 0.5f)
            {
                SetAnimation(currentAnim = shotAnimations[2], true);
            }
            else
            {
                SetAnimation(currentAnim = shotAnimations[0], true);
            }
        }
        else
        {
            SetAnimation(baseAnim, true);
        }
        
    }

    private void CalculateMovement()
    {
        //limitazione movimento player
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, limitX.x, limitX.y), Mathf.Clamp(transform.position.y, limitY.x, limitY.y), 0);
    }


    void SetAnimation(string anim, bool loop)
    {
        //if (currentAnim == anim) return;

        skeletonAnimation.state.SetAnimation(0, anim, loop);
    }

    public void AddHealth(float amount)
    {
        // Se la vita è già al massimo, non raccogliere la cura e interrompi il codice
        if (health >= maxHealth) return;

        // Aggiungi i 10 punti della cura
        health += amount;

        // Se la vita supera 100 (es. 95 + 10 = 105), il Clamp la inchioda a 100
        health = Mathf.Clamp(health, 0f, maxHealth);

        // Invia il valore finale (100) alla UI
        if (UIController.Instance != null)
        {
            UIController.Instance.UpdateHealthSlider(health, maxHealth);
        }

        if (hitEffect != null)
        {
            hitEffect.FlashOnce(colorHealth, hitEffect.defaultDuration);
        }
    }
    public bool AddShield(float amount)
    {
        if (shield >= maxShield) return false;

        shield = Mathf.Clamp(shield + amount, 0f, maxShield);

        if (UIController.Instance != null)
        {
            UIController.Instance.UpdateShieldSlider(shield, maxShield);
        }

        if (hitEffect != null)
        {
            hitEffect.FlashOnce(colorShield, hitEffect.defaultDuration);
        }
        return true;
    }


    // Punti Ki: li danno i nemici uccisi (EnemyData.KiPoint). Durante il Kiai non se ne guadagnano.
    public void AddKi(float amount)
    {
        if (amount <= 0f || isDead) return;
        if (kiai != null && kiai.IsActive) return;

        ki = Mathf.Clamp(ki + amount, 0f, maxKi);

        if (UIController.Instance != null)
        {
            UIController.Instance.UpdateKiSlider(ki, maxKi);
        }
    }

    public bool IsKiFull => maxKi > 0f && ki >= maxKi;

    // Il Kiai si usa solo a barra piena e la svuota del tutto
    public void TryUseKiai()
    {
        if (isDead || !IsKiFull || kiai == null || kiai.IsActive) return;

        ki = 0f;
        if (UIController.Instance != null)
        {
            UIController.Instance.UpdateKiSlider(ki, maxKi);
        }

        if (hitEffect != null)
        {
            hitEffect.FlashOnce(colorKi, hitEffect.defaultDuration);
        }
        kiai.Fire(transform.position);
    }

    public void TakeDamage(float damage)
    {
        if(isDead) return;
        // Lo scudo assorbe il danno prima della vita; quello che avanza passa alla vita
        if (shield > 0f)
        {
            float absorbed = Mathf.Min(shield, damage);
            shield -= absorbed;
            damage -= absorbed;

            if (UIController.Instance != null)
            {
                UIController.Instance.UpdateShieldSlider(shield, maxShield);
            }

            if (damage <= 0f)
            {
                if (hitEffect != null) hitEffect.FlashOnce(colorShield, hitEffect.defaultDuration);
                return;
            }
        }

        health -= damage;

        if(UIController.Instance != null)
        {
            UIController.Instance.UpdateHealthSlider(health, maxHealth);
        }

        if (health <= 0)
        {
            isDead = true;
            GameManager.Instance.ProcessPlayerDeath();
        }

        hitEffect.FlashOnce(colorDamage, hitEffect.defaultDuration);
    }

    


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BulletEnemy"))
        {
            TakeDamage(collision.gameObject.GetComponent<Projectile2D>().damage);
        }
    }

    private void HandleMoveInput(Vector2 input) => moveInput = input;
    

    
}
