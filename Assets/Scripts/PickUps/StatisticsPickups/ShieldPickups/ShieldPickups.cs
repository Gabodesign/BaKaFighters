using UnityEngine;

/// <summary>
/// Pickup scudo: riempie la barra scudo del player. Finché lo scudo ha punti, i colpi scalano lo scudo
/// e non la vita. Se lo scudo è già pieno il pickup non viene raccolto.
/// Si usa come HealthPickups: prefab con collider Is Trigger e, volendo, SaveableObject.
/// </summary>
public class ShieldPickups : MonoBehaviour
{
    [Header("Valore scudo")]
    public string playerTag = "Player";
    public float shieldAmount = 50f;
    private bool consumato;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (consumato) return;
        if (!collision.gameObject.CompareTag(playerTag)) return;

        var player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Scudo già pieno: il pickup resta dov'è
        if (!player.AddShield(shieldAmount)) return;

        consumato = true;
        if (TryGetComponent(out SaveableObject saveable)) saveable.MarkDestroyed();
        AudioManager.instance.PlaySFX(AudioManager.instance.powerupShield);
        Destroy(gameObject);
    }
}
