using UnityEngine;

public class BossHitBox : MonoBehaviour
{
    public enum HitboxType { Body, Core};
    [SerializeField] private BossController boss;
    [SerializeField] private HitboxType hitboxType = HitboxType.Body;


    private void Awake()
    {
        if(boss == null) boss = GetComponentInParent<BossController>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //verifico se il boss è stato assegnato e se l'oggetto che ha colpito il boss è un proiettile
        if (boss == null || !collision.gameObject.CompareTag("Bullet")) return;
        if(!collision.gameObject.TryGetComponent(out Projectile2D projectile)) return;

        if (hitboxType == HitboxType.Body) boss.OnBodyHit(projectile.damage);
        else boss.OnCoreHit(projectile.damage);
    }
}
