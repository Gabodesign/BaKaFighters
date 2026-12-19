using NUnit.Framework;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Enemy
{
    [Header("Spine")]
    [SerializeField] private SkeletonAnimation spine;
    [SerializeField] private string idleAnim = "Idle";
    [SerializeField] private string openAnim = "Open";
    [SerializeField] private string launchAnim = "Enemy_Launch";
    [SerializeField] private string closeAnim = "Close";

    [Header("Nemici generati")]
    [Tooltip("Un solo nemico = genera sempre quello. Più nemici = ne sceglie uno a caso ogni volta")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [Tooltip("Invece che a caso, li usa uno dopo l'altro nell'ordine della lista")]
    [SerializeField] private bool pickInOrder = false;
    [Tooltip("Da dove compaiono (di solito la bocca). Se vuoto, dal centro dello spawner")]
    [SerializeField] private Transform spawnPoint;
    [Tooltip("Spuntato: i nemici compaiono dalla PUNTA dell'osso indicato qui sotto (l'apertura della bocca), e non dall'origine dell'osso. " +
             "Tolto: compaiono dallo Spawn Point")]
    [SerializeField] private bool spawnAtBoneTip = true;
    [Tooltip("Osso della bocca nello scheletro Spine. La sua punta è lontana dall'origine quanto è lunga l'osso (per la Bocca, verso l'alto)")]
    [SerializeField] private string spawnBoneName = "Bocca";
    [Tooltip("Spostamento finale in unità del mondo, per aggiustare a occhio il punto in cui compaiono (X a destra, Y in alto)")]
    [SerializeField] private Vector2 spawnOffset = Vector2.zero;
    [Tooltip("Cartella della scena in cui mettere i nemici generati (di solito Enemies dentro Level). " +
             "Un prefab non può tenere un riferimento alla scena: se è vuoto la cerca per nome")]
    [SerializeField] private Transform enemiesContainer;
    [SerializeField] private string enemiesContainerName = "Enemies";
    [Tooltip("Direzione in cui vanno i nemici generati (Forward = verso sinistra)")]
    [SerializeField] private DIRECTION spawnDirection = DIRECTION.Forward;
    [Tooltip("Moltiplicatore della velocità dei nemici generati (1 = normale)")]
    [SerializeField] private float spawnedSpeedMultiplier = 1f;
    [Tooltip("Spuntato: i nemici generati contano nelle statistiche delle uccisioni. Tolto: non contano (consigliato)")]
    [SerializeField] private bool countSpawnedInStats = false;

    [Header("Quando lo si supera")]
    [Tooltip("Quando lo spawner esce dal lato sinistro dello schermo (il player l'ha superato) smette di generare nemici: " +
             "altrimenti i nuovi nemici comparirebbero alle spalle del player")]
    [SerializeField] private bool stopWhenPassed = true;
    [Tooltip("Posizione orizzontale sullo schermo sotto cui lo spawner è considerato superato (0 = bordo sinistro dello schermo, " +
             "negativo = fuori dallo schermo a sinistra)")]
    [SerializeField] private float passedViewportX = -0.1f;
    [Tooltip("Dopo averlo superato, i nemici che ha generato e che sono fuori dallo schermo vengono eliminati")]
    [SerializeField] private bool removeOffscreenEnemiesWhenPassed = true;

    [Header("Ciclo")]
    [Tooltip("Pausa tra una serie di nemici e la successiva (secondi)")]
    [SerializeField] private float restTime = 3f;
    [Tooltip("Quanti nemici genera ogni volta che si apre")]
    [SerializeField] private int enemiesPerBurst = 3;
    [Tooltip("Secondi tra un nemico e il successivo dentro la stessa serie")]
    [SerializeField] private float launchInterval = 0.6f;
    [Tooltip("Massimo di nemici generati ancora vivi nello stesso momento: sopra questo numero non ne crea altri")]
    [SerializeField] private int maxAlive = 6;
    [Tooltip("Quanti nemici può generare in tutto prima di fermarsi (0 = senza limite)")]
    [SerializeField] private int totalLimit = 0;

    private readonly List<GameObject> spawned = new List<GameObject>();
    private int totalSpawned;
    private int nextIndex;
    private bool initialized;
    private bool sequenceStarted;


    public override void Start()
    {
        base.Start();

        if (spine == null) spine = GetComponentInChildren <SkeletonAnimation>();
        if(TryGetComponent(out EnemyActivation _))
        {
            enabled = false;
        }
        else
        {
            BeginSequence();
        }
        initialized = true;
    }

    // OnEnable viene chiamato anche prima di Start: lì non si deve fare niente
    private void OnEnable()
    {
        if (initialized) BeginSequence();
    }

    private void BeginSequence()
    {
        if (sequenceStarted) return;
        sequenceStarted = true;
        StartCoroutine(SpawnerRoutine());
    }

    private IEnumerator SpawnerRoutine()
    {
        Play(idleAnim, true);

        while (true)
        {
            yield return new WaitForSeconds(restTime);

            if (LimitReached()) yield break; // ha generato tutto quello che poteva: resta lì come un ostacolo

            // Superato dal player: non genera più nulla, e ripulisce i nemici rimasti fuori dallo schermo
            if (stopWhenPassed && IsPassed())
            {
                yield return CleanupRoutine();
                yield break;
            }

            // Si apre; finita l'apertura la bocca resta aperta (Enemy_Launch in coda), senza tornare alla posa di base
            float time = PlayThen(openAnim, launchAnim, true);
            if (time > 0f) yield return new WaitForSeconds(time);

            // Genera la serie di nemici, uno alla volta: a ogni nemico la pulsazione di Enemy_Launch riparte da capo
            int count = Mathf.Max(1, enemiesPerBurst);
            for (int i = 0; i < count; i++)
            {
                if (LimitReached() || AliveCount() >= maxAlive) break;
                if (stopWhenPassed && IsPassed()) break; // superato a metà serie: non ne genera altri

                PlayLaunchPulse();
                SpawnOne();
                yield return new WaitForSeconds(launchInterval);
            }

            // Si richiude e torna in Idle (messo in coda, così non c'è nessun salto di posa)
            time = PlayThen(closeAnim, idleAnim, true);
            if (time > 0f) yield return new WaitForSeconds(time);
        }
    }

    private bool LimitReached() => totalLimit > 0 && totalSpawned >= totalLimit;

    // Lo spawner è dietro il player: è uscito dal bordo sinistro dello schermo
    private bool IsPassed()
    {
        Camera cam = Camera.main;
        if (cam == null) return false;

        return cam.WorldToViewportPoint(transform.position).x < passedViewportX;
    }

    // Dopo il superamento elimina, via via che escono dallo schermo, i nemici generati ancora vivi (se è attivo)
    private IEnumerator CleanupRoutine()
    {
        if (!removeOffscreenEnemiesWhenPassed) yield break;

        while (AliveCount() > 0)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                foreach (GameObject e in spawned)
                {
                    if (e != null && IsOffScreen(cam, e.transform.position)) Destroy(e);
                }
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    private static bool IsOffScreen(Camera cam, Vector3 worldPosition)
    {
        Vector3 view = cam.WorldToViewportPoint(worldPosition);
        return view.x < -0.15f || view.x > 1.15f || view.y < -0.2f || view.y > 1.2f;
    }

    private int AliveCount()
    {
        spawned.RemoveAll(e => e == null);
        return spawned.Count;
    }

    private void SpawnOne()
    {
        GameObject prefab = PickPrefab();
        if (prefab == null) return;

        Vector3 position = GetSpawnPosition();

        GameObject enemyObject = Instantiate(prefab, position, Quaternion.identity, FindContainer());
        spawned.Add(enemyObject);
        totalSpawned++;

        if (enemyObject.TryGetComponent(out Enemy enemy))
        {
            enemy.dir = spawnDirection;
            enemy.SpeedMultiplier = spawnedSpeedMultiplier;
            // I nemici generati di solito non entrano nelle statistiche, altrimenti uno spawner infinito falserebbe la percentuale
            enemy.CountTowardsTotal = countSpawnedInStats;
            enemy.CountKill = countSpawnedInStats;
        }

        // Come i nemici delle ondate: tutti sul layer Enemies, figli compresi
        int layer = LayerMask.NameToLayer("Enemies");
        if (layer >= 0)
        {
            foreach (Transform t in enemyObject.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
        }
    }

    // Punto in cui compare il nemico: la punta dell'osso della bocca (come per la canna del boss), oppure lo Spawn Point
    private Vector3 GetSpawnPosition()
    {
        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;

        if (spawnAtBoneTip && spine != null && !string.IsNullOrEmpty(spawnBoneName))
        {
            Spine.Bone bone = spine.Skeleton.FindBone(spawnBoneName);
            if (bone != null)
            {
                // L'origine dell'osso sta alla base della bocca: la punta è a una "lunghezza" di distanza lungo l'osso
                bone.LocalToWorld(bone.Data.Length, 0f, out float tipX, out float tipY);
                position = spine.transform.TransformPoint(new Vector3(tipX, tipY, 0f));
            }
            else
            {
                Debug.LogWarning($"{name}: osso '{spawnBoneName}' non trovato nello scheletro, uso lo Spawn Point.");
            }
        }

        position += (Vector3)spawnOffset;
        position.z = transform.position.z;
        return position;
    }

    // A caso (un solo elemento = sempre quello) oppure a rotazione. Gli elementi vuoti della lista si saltano
    private GameObject PickPrefab()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning($"{name}: la lista dei nemici da generare è vuota.");
            return null;
        }

        for (int attempt = 0; attempt < enemyPrefabs.Length; attempt++)
        {
            int index;
            if (pickInOrder)
            {
                index = nextIndex % enemyPrefabs.Length;
                nextIndex++;
            }
            else
            {
                index = Random.Range(0, enemyPrefabs.Length);
            }

            if (enemyPrefabs[index] != null) return enemyPrefabs[index];
        }
        return null;
    }

    // Prima il riferimento trascinato, poi la ricerca per nome. Senza cartella i nemici compaiono comunque, ma fuori dal livello
    private Transform FindContainer()
    {
        if (enemiesContainer != null) return enemiesContainer;

        if (!string.IsNullOrEmpty(enemiesContainerName))
        {
            GameObject found = GameObject.Find(enemiesContainerName);
            if (found != null)
            {
                enemiesContainer = found.transform;
                return enemiesContainer;
            }
        }

        Debug.LogWarning($"{name}: cartella '{enemiesContainerName}' non trovata nella scena, i nemici compaiono fuori dal livello.");
        return null;
    }

    // ---------- Animazioni ----------

    // Una pulsazione di Enemy_Launch che riparte da capo a ogni nemico generato. Poi Enemy_Launch continua in loop:
    // un'animazione non in loop, quando finisce, riporta lo scheletro alla posa di base (bocca chiusa) e il colpo successivo
    // sembrerebbe partire da un altro stato
    private void PlayLaunchPulse()
    {
        if (!HasAnimation(launchAnim)) return;

        Spine.TrackEntry entry = spine.AnimationState.SetAnimation(0, launchAnim, false);
        entry.MixDuration = 0f;
        spine.AnimationState.AddAnimation(0, launchAnim, true, 0f);
    }

    // Riproduce un'animazione una volta e ne mette un'altra in coda; restituisce la durata della prima
    private float PlayThen(string animName, string nextAnim, bool nextLoop)
    {
        float duration = PlayInternal(animName, false);
        if (HasAnimation(nextAnim)) spine.AnimationState.AddAnimation(0, nextAnim, nextLoop, 0f);
        return duration;
    }

    private bool HasAnimation(string animName)
    {
        return spine != null && !string.IsNullOrEmpty(animName) && spine.Skeleton.Data.FindAnimation(animName) != null;
    }

    private void Play(string animName, bool loop) => PlayInternal(animName, loop);

    private float PlayTimed(string animName) => PlayInternal(animName, false);

    private float PlayInternal(string animName, bool loop)
    {
        if (spine == null || string.IsNullOrEmpty(animName)) return 0f;
        Spine.Animation anim = spine.Skeleton.Data.FindAnimation(animName);
        if (anim == null)
        {
            Debug.LogWarning($"{name}: animazione '{animName}' non trovata nello scheletro.");
            return 0f;
        }

        spine.AnimationState.SetAnimation(0, animName, loop);
        return anim.Duration;
    }
}
