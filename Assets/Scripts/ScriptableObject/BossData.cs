using UnityEngine;
[CreateAssetMenu(fileName = "NewBossData", menuName = "BaKa/BossData")]
public class BossData : ScriptableObject
{
    [Header("Dati Boss")]
    public string bossName = "name boss";
    public int scoreValue = 1000;

    [Header("statistiche")]
    public float health = 100f;
    public float faintDuration = 15f;
    [Header("Animazioni Spine")]
    public string idleAnimation = "idle";
    public string faintStartAnimation = "Faint_preparazione";
    public string faintLoopAnimation = "Faint_Idle";


    [Header("Hitbox")]
    public string bodySlotName = "Collider Testa";
    public string coreSlotName = "Collider Core";
}


[System.Serializable]
public class BossPhase
{
    [Header("Fase di stordimento")]
    public float stunMax = 100f;
    public float stunPerDamage = 1f;

    [Header("Movimento")]
    public float moveSpeed = 1f;

    [Header("Attacco")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 8f;
    public float bulletDamage = 1f;
    public float attackInterval = 2f;
}