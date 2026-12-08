using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(fileName = "NewBossData", menuName = "BaKa/BossData")]
public class BossData : ScriptableObject
{
    [Header("Dati Boss")]
    public string bossName = "name boss";
    public int scoreValue = 1000;
    public float victoryDelay = 3f;


    [Header("statistiche")]
    public float maxHealth = 100f;
    public float faintDuration = 15f;
    [Range(0f, 1f)]
    public float phaseTwoThreshold = 0.5f;


    [Header("Tempi (secondi)")]
    public float introDuration = 2f;
    public float transitionDuration = 2f;

    [Header("Animazioni Spine")]
    public string idleAnimation = "idle";
    public string faintStartAnimation = "Faint_preparazione";
    public string faintLoopAnimation = "Faint_Idle";

    [Header("Animazioni Spine Attacco")]
    public string cannonBoneName = "cannone4";
    public string shootPrepAnim = "Sparo Cannone Peparazione";
    public string shootAnim = "Sparo Cannone";
    public string shootLoopAnim = "Sparo Cannone_Loop";

    [Header("Fasi della BossFight")]
    public List<BossPhase> phases = new List<BossPhase>();

    [Header("Hitbox")]
    public string bodySlotName = "Collider Testa";
    public string coreSlotName = "Collider Core";

    public BossPhase GetPhase(int phaseNumber)
    {
        if (phases == null || phases.Count == 0) return new BossPhase();
        return phases[Mathf.Clamp(phaseNumber - 1, 0, phases.Count - 1)];
    }
}


[System.Serializable]
public class BossPhase
{
    [Header("Fase di stordimento")]
    public float stunMax = 100f;
    public float stunPerDamage = 1f;
    public float stunDecayPerSecond = 0f;
    public float stunMaxGrowthPerFaint = 0f;

    [Header("Movimento")]
    public float moveSpeed = 1f;
    public float moveCenterOffset = 0f;
    public float moveAmplitude = 3f;

    [Header("Attacco")]
    public GameObject bulletPrefab;
    public float attackInterval = 2f;
    public float bulletSpeed = 8f;
    public float bulletDamage = 1f;
    public int projectilesPerShot = 4;
    public int volleysPerAttack = 3;
    public float volleyInterval = 0.4f;
    public float spreadAngle = 12f;
    public bool aimAtPlayer = true;

    [Header("Detriti")]
    public GameObject[] debrisPrefabs;
    public int debrisForWave = 3;
    public float limitDebrisMinX = -8f;
    public float limitDebrisMaxX = 10f;
    public float debrisInterval = 3f;
    public float debrisSpeed = 3f;
    public float debrisDamage = 1f;
    public float debrisLifeTime = 6f;
    public float debrisRotationSpeed = 180f;

    [Header("Spawn Nemici per seconda fase")]

    public GameObject[] enemyPrefabs;
    public int enemiesForWave = 3;
    public float enemyInterval = 3f;
    public float enemySpeed = 1.5f;
    public int limitMaxEnemiesAlive = 4;
    public float limitEnemyMinY = -3f;
    public float limitEnemyMaxY = 3f;
}