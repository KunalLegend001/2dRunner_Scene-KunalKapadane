using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;
    public float radius = 0.5f;
    public LayerMask enemyLayer;

    private NetworkPlayer networkPlayer;
    private PlayerInputHandler inputHandler;
    private void Awake()
    {
        networkPlayer = GetComponent<NetworkPlayer>();
        inputHandler = GetComponent<PlayerInputHandler>();
    }

    public void PerformAttack()
    {
        if (!networkPlayer.HasStateAuthority())
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            radius,
            enemyLayer
        );

        foreach (var hit in hits)
            hit.GetComponent<EnemyBase>()?.TakeDamage(1);
        inputHandler.ConsumeAttack();
    }
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red; // Red for attack
        Gizmos.DrawWireSphere(attackPoint.position, radius);
    }

}
