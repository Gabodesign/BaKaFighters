using Spine.Unity;
using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    //Stati del boss, per gestire le varie fasi della bossfight
    public enum BossState{Waiting, Intro, Attack, Faint, Transition, Dead }
    [Header("Dati Boss")]
    [SerializeField] private SkeletonAnimation spine;
    [SerializeField] private BossData bossData;
    [SerializeField] private HitEffect hitEffect;

    [Header("HitBox componenti per lo stordimento e vita del boss")]
    [SerializeField] private BossHitBox bodyHitBox;
    [SerializeField] private BossHitBox coreHitBox;
    [SerializeField] private BossUI bossUI;
    
    private BossState state = BossState.Waiting;
    private int phase = 1;
    private float health;
    private float stun;
    private float currentStunMax;

    public BossState State => state;
    public int Phase => phase;
    public bool isVulnerable => state == BossState.Faint;

    private void Awake()
    {
        if (bossData == null)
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
        if (bossUI != null) bossUI.SetName(bossData.bossName); 
        health = bossData.maxHealth;
        currentStunMax = bossData.GetPhase(1).stunMax;
    }

    private void Start()
    {
        //iniziamo la routine di intro del boss, che lo fa apparire e iniziare la bossfight
        PlayAnimation(bossData.idleAnimation, true);
    }
    private void Update()
    {
        
    

    //Fase di attacco, il boss attacca il giocatore con le sue mosse

    //fase in Faint (Stordito), abilitiamo il coreHitBox e disabilitiamo il bodyHitBox, così il giocatore può colpire il boss al core per ucciderlo.

    //Cambio fase del boss, con eventuale animazione di transizione 

    }

    //Aggiorna lo stato delle hitbox in base alla vulnerabilità del boss
    public void UpdateHitBox()
    {
        if (bodyHitBox != null) bodyHitBox.gameObject.SetActive(!isVulnerable);
        if (coreHitBox != null) coreHitBox.gameObject.SetActive(isVulnerable);
    }

    //Fase di waitinig, il boss è in attesa di essere attivato per iniziare la bossfight 
    public void StartFight()
    {
        if(state != BossState.Waiting) return;
        StartCoroutine(IntroRoutine());
    }
    
    private IEnumerator IntroRoutine()
    {
        //iniziamo la routine di intro del boss, che lo fa apparire e iniziare la bossfight
        state = BossState.Intro;
        UpdateHitBox();
        if (bossUI != null)
        {
            bossUI.Show();
            bossUI.SetHealth(health, bossData.maxHealth, true);
            bossUI.SetStun(stun, currentStunMax, true);

        }
        
        yield return new WaitForSeconds(bossData.introDuration);
        state = BossState.Attack;
    }


    private void Flash()
    {
        if (hitEffect != null) hitEffect.FlashOnce();
    }

    // Come PlayAnimation, ma restituisce la durata dell'animazione (0 se non esiste)
    private float PlayAnimationTimed(string animName)
    {
        if (!PlayAnimation(animName, false)) return 0f;
        return spine.Skeleton.Data.FindAnimation(animName).Duration;
    }

    // Se l'animazione non esiste nello scheletro non facciamo andare in errore il boss
    private bool PlayAnimation(string animationName, bool loop)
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
