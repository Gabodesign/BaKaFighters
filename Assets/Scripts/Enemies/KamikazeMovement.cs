using UnityEngine;

public class KamikazeMovement : MonoBehaviour, IEnemyMovement
{
    private Enemy enemy;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }
    public void Move()
    {
        //controllo se il player è nel raggio di rilevamento
        if (enemy != null) 
        {
            //movimento Kaminkaze verso il player
            if (enemy.PlayerTransform == null) return;
            Vector2 direction = ((Vector2)enemy.PlayerTransform.position - enemy.Rb.position).normalized;
            enemy.Rb.linearVelocity = direction * enemy.MoveSpeed;
        }
    }

}
