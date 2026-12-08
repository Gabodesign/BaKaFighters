using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    //Stati del boss, per gestire le varie fasi della bossfight
    [Header("Dati Boss")]
    [SerializeField] private SkeletonAnimation spine;
    [SerializeField] private BossData bossData;
    [SerializeField] private HitEffect hitEffect;

    [Header("HitBox componenti per lo stordimento e vita del boss")]
    [SerializeField] private BossHitBox bodyHitBox;
    [SerializeField] private BossHitBox coreHitBox;
    [SerializeField] private BossUI bossUI;

    [Header("Stati del boss")]
    private StateMachine<IState> stateMachine;
    private BossWaitingState waitingState;
    private BossIntroState introState;
    private BossAttackState attackState;
    private BossFaintState faintState;
    private BossTransitionState transitionState;
    private BossDeadState deadState;

    private float baseY;
    private float moveTime;
    private Transform player;
    public BossData Data => bossData;
    public StateMachine<IState> StateMachine => stateMachine;
    public BossUI BossUI => bossUI;
    public BossPhase CurrentPhaseStats => bossData.GetPhase(phase);
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private int phase = 1;
    private float health;
    private float stun;
    private float currentStunMax;
    public int Phase => phase;
    public float Health => health;
    public float Stun => stun;
    public float CurrentStunMax => currentStunMax;
    public bool IsStunFull => stun >= currentStunMax;
    public bool IsVulnerableCore => stateMachine != null && stateMachine.GetCurrentState() == faintState;
    public bool IsDead => health <= 0f;
    public bool EnterPhaseTwo => phase == 1 && health <= Data.maxHealth * Data.phaseTwoThreshold;
    private void Awake()
    {
        if (Data == null)
        {
            Debug.LogError("BossController: BossData non assegnato!");
            return;
        }
        if (bodyHitBox == null)
        {
            Debug.LogError("BossController: bodyHitBox non assegnato!");
            return;
        }
        if (coreHitBox == null)
        {
            Debug.LogError("BossController: CoreHitBox non assegnato!");
            return;
        }

        if (spine == null) spine = GetComponent<SkeletonAnimation>();
        if (hitEffect == null) hitEffect = GetComponent<HitEffect>();
        if (bossUI != null) bossUI.SetName(Data.bossName); 
        health = Data.maxHealth;
        currentStunMax = Data.GetPhase(1).stunMax;

        //Creare la macchina a stati e inizializzare gli stati del boss
        stateMachine = new StateMachine<IState>();
        waitingState = new BossWaitingState(this, stateMachine);
        introState = new BossIntroState(this, stateMachine);
        attackState = new BossAttackState(this, stateMachine);
        faintState = new BossFaintState(this, stateMachine);
        transitionState = new BossTransitionState(this, stateMachine);
        deadState = new BossDeadState(this);
        //Collego le transizioni tra gli stati del boss
        waitingState.SetTransitions(introState);
        introState.SetTransitions(attackState);
        attackState.SetTransitions(faintState);
        faintState.SetTransitions(attackState, transitionState, deadState);
        transitionState.SetTransitions(attackState);
    }
    private void Update()
    {
        stateMachine.Update();
    }


    //Aggiorna lo stato delle hitbox in base alla vulnerabilità del boss
    public void SetHitbox(bool bodyActive, bool coreActive)
    {
        if (bodyHitBox != null) bodyHitBox.gameObject.SetActive(bodyActive);
        if (coreHitBox != null) coreHitBox.gameObject.SetActive(coreActive);
    }

    public void SetStunValue(float value, bool instant)
    {
        stun = Mathf.Clamp(value, 0f, currentStunMax);
        if (bossUI != null) bossUI.SetStun(stun, currentStunMax, instant);
    }

    //funzioni per gestire l'inizio della bossfight e la transizione tra gli stati

    public void StartWaitingBoss()
    {
        stateMachine.ChangeState(waitingState);
    }

    public void StartBossFight()
    {
        waitingState.StartFight();
    }

    public void StartShootAnimation()
    {
        if (PlayAnimation(Data.shootAnim, false) && spine != null)
            spine.AnimationState.AddAnimation(0, Data.shootLoopAnim, true, 0f);
    }

    public void StartFaintAnimation()
    {
        if (PlayAnimation(Data.faintStartAnimation, false) && spine != null)
            spine.AnimationState.AddAnimation(0, Data.faintLoopAnimation, true, 0f);
    }


    // Fine del Faint senza che la vita sia arrivata alla soglia: la barra riparte da zero con un massimo più alto
    public void IncreaseStunMaxForNextFaint()
    {
        stun = 0f;
        currentStunMax += CurrentPhaseStats.stunMaxGrowthPerFaint;
        if (bossUI != null) bossUI.SetStun(stun, currentStunMax, true);
    }

    public void EnterPhaseTwoReset()
    {
        Debug.Log("Entriamo nella seconda fase del boss!");
        phase = 2;
        stun = 0f;
        currentStunMax = Data.GetPhase(phase).stunMax;
        if (bossUI != null) bossUI.SetStun(stun, currentStunMax, true);
    }


    //Movimento su e giù del boss, con movimento fluido
    public void UpdateMovementAndStunDecay()
    {
        BossPhase stats = CurrentPhaseStats;
        moveTime += Time.deltaTime * stats.moveSpeed;

        Vector3 pos = transform.localPosition;
        pos.y = baseY + stats.moveCenterOffset + Mathf.Sin(moveTime) * stats.moveAmplitude;
        transform.localPosition = pos;

        // Se il giocatore non spara la barra scende da sola (solo nelle fasi che lo prevedono)
        if (stats.stunDecayPerSecond > 0f && stun > 0f)
        {
            stun = Mathf.Max(0f, stun - stats.stunDecayPerSecond * Time.deltaTime);
            if (bossUI != null) bossUI.SetStun(stun, currentStunMax, true);
        }
    }

    //colpo sul corpo: aumenta lo stordimento, ma non toglie vita al boss, fase solo in attacco
    public void OnBodyHit(float damage)
    {
        if (stateMachine.GetCurrentState() != attackState) return;

        Flash();
        stun = Mathf.Min(stun + damage * CurrentPhaseStats.stunPerDamage, currentStunMax);
        if (bossUI != null) bossUI.SetStun(stun, currentStunMax);
    }

    //Colpo sul nucleo: toglie vita, ma solo mentre il boss è in Faint.</summary>
    public void OnCoreHit(float damage)
    {
        if (stateMachine.GetCurrentState() != faintState) return;

        Flash();
        health = Mathf.Max(health - damage, 0f);
        if (bossUI != null) bossUI.SetHealth(health, Data.maxHealth);
    }


    public void DropDebris(BossPhase stats)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        // Altezza di partenza: appena sopra il bordo alto dello schermo
        float spawnY = cam.ViewportToWorldPoint(new Vector3(0.5f, 1.1f, 0f)).y;
        int count = stats.debrisForWave;
        for (int i = 0; i < count; i++)
        {
            //limiti orizzontali per spawnare i detriti in modo casuale
            float x = Mathf.Lerp(stats.limitDebrisMinX, stats.limitDebrisMaxX, (i + Random.value) / count);
            Vector3 pos = new Vector3(x, spawnY, transform.position.z);
            // Scegli un prefab casuale tra quelli disponibili per i detriti
            GameObject prefab = stats.debrisPrefabs[Random.Range(0, stats.debrisPrefabs.Length)];
            if (prefab == null) return;
            // Instanzia il detrito e lancialo con le proprietà specificate
            GameObject debris = Instantiate(prefab, pos, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            if (debris.TryGetComponent(out BossDebris debrisScript))
            {
                float spin = stats.debrisRotationSpeed * (Random.value < 0.5f ? -1f : 1f);
                debrisScript.Launch(stats.debrisSpeed, spin, stats.debrisLifeTime, stats.debrisDamage);
            }
            else
            {
                Debug.LogWarning($"{name}: il prefab {prefab.name} non ha lo script BossDebris!");
                Destroy(debris);
                return;
            }
        }
    }


    public void SpawnEnemies(BossPhase stats)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        spawnedEnemies.RemoveAll(e => e == null);
        float x = cam.ViewportToWorldPoint(new Vector3(1.1f, 0.5f, 0f)).x;
        int layer = LayerMask.NameToLayer("Enemies");

        for (int i = 0; i < stats.enemiesForWave; i++)
        {
            if (spawnedEnemies.Count >= stats.limitMaxEnemiesAlive) return;

            GameObject prefab = stats.enemyPrefabs[Random.Range(0, stats.enemyPrefabs.Length)];
            if (prefab == null) continue;

            Vector3 pos = new Vector3(x, Random.Range(stats.limitEnemyMinY, stats.limitEnemyMaxY), transform.position.z);
            GameObject enemy = Instantiate(prefab, pos, Quaternion.identity);
            if (enemy.TryGetComponent(out Enemy enemyScript))
            {
                enemyScript.SpeedMultiplier = stats.enemySpeed;
            }
            if (layer >= 0)
            {
                foreach (Transform t in enemy.GetComponentsInChildren<Transform>(true))
                    t.gameObject.layer = layer;
            }
            spawnedEnemies.Add(enemy);
        }
    }

    public void DestroySpawnedEnemies()
    {
        foreach (GameObject e in spawnedEnemies)
            if (e != null) Destroy(e);
        spawnedEnemies.Clear();
    }

    //Metodo per gestire il fuoco dei proiettili del boss, calcolando la posizione della canna e la direzione del fuoco in base alla posizione del giocatore
    public void FireVolley(BossPhase stats)
    {
        if (stats.bulletPrefab == null || spine == null)
        {
            Debug.LogWarning($"{name}: manca il Bullet Prefab nella fase {phase} del Boss Data.");
            return;
        }

        Vector3 origin = GetCannonTip();
        Vector2 baseDir = Vector2.left;
        if (stats.aimAtPlayer)
        {
            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) player = p.transform;
            }
            if (player != null) baseDir = ((Vector2)(player.position - origin)).normalized;
        }

        int count = Mathf.Max(1, stats.projectilesPerShot);
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++)
        {
            // Ventaglio centrato sulla direzione base
            float angle = baseAngle + (i - (count - 1) * 0.5f) * stats.spreadAngle;
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            GameObject bullet = Instantiate(stats.bulletPrefab, origin, Quaternion.Euler(0f, 0f, angle));
            if (bullet.TryGetComponent(out Projectile2D proj))
            {
                proj.Launch(dir, stats.bulletSpeed, stats.bulletDamage);
                Destroy(bullet, proj.maxLifetime);
            }
        }

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.bullet);
    }

    //Metodo per ottenere la posizione della punta della canna del boss, utilizzando le ossa dello scheletro Spine
    private Vector3 GetCannonTip()
    {
        Spine.Bone bone = spine.Skeleton.FindBone(Data.cannonBoneName);
        if (bone == null) return transform.position;

        bone.LocalToWorld(bone.Data.Length, 0f, out float tipX, out float tipY);
        Vector3 world = spine.transform.TransformPoint(new Vector3(tipX, tipY, 0f));
        world.z = transform.position.z;
        return world;
    }


    // effetto di flash quando il boss subisce danno
    public void Flash()
    {
        if (hitEffect != null) hitEffect.FlashOnce();
    }

    // Come PlayAnimation, ma restituisce la durata dell'animazione (0 se non esiste)
    public float PlayAnimationTimed(string animName)
    {
        if (!PlayAnimation(animName, false)) return 0f;
        return spine.Skeleton.Data.FindAnimation(animName).Duration;
    }

    // Se l'animazione non esiste nello scheletro non facciamo andare in errore il boss
    public bool PlayAnimation(string animationName, bool loop)
    {
        if (spine == null) return false;
        if (spine.Skeleton.Data.FindAnimation(animationName) == null) 
        {
            Debug.LogWarning("BossController: Animation not found: " + animationName);
            return false; 
        }
        spine.AnimationState.SetAnimation(0, animationName, loop);
        return true;
    }



}
