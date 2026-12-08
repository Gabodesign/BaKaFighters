using UnityEngine;

/// <summary>
/// Detrito lanciato dal boss: cade ruotando su se stesso, fa danno al giocatore se lo tocca
/// e si distrugge dopo qualche secondo. Va su un prefab con uno sprite e un Collider2D (Is Trigger),
/// così non rimbalza sui proiettili: li gestisce lo script.
/// </summary>
public class BossDebris : MonoBehaviour
{
    [Header("Distruzione")]
    [SerializeField] private int hitsToDestroy = 1;

    private float fallSpeed;
    private float rotationSpeed;
    private float damage;

    private void Reset()
    {
        if (TryGetComponent(out Collider2D col)) col.isTrigger = true;
    }

    public void Launch(float fallSpeed, float rotationSpeed, float lifetime, float damage)
    {
        this.fallSpeed = fallSpeed;
        this.rotationSpeed = rotationSpeed;
        this.damage = damage;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Il giocatore può distruggere il detrito sparandogli: il proiettile si consuma
        if (other.CompareTag("Bullet"))
        {
            if (hitsToDestroy <= 0) return;

            Destroy(other.gameObject);
            hitsToDestroy--;
            if (hitsToDestroy <= 0) Destroy(gameObject);
            return;
        }

        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null) player.TakeDamage(damage);
        Destroy(gameObject);
    }
}
