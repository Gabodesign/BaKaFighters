using Spine.Unity;
using System.Collections;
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

    private int phase = 1;
    private float health;
    private float stun;
    private float currentStunMax;
    public BossData Data => bossData;
    public StateMachine<IState> StateMachine => stateMachine;
    public int Phase => phase;
    public bool isVulnerable;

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

    private void Start()
    {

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


    public void StartWaitingBoss()
    {
        stateMachine.ChangeState(waitingState);
    }

    public void StartBossFight()
    {
        waitingState.StartFight();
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
