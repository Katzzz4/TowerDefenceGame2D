using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    public float attackDamage = 25f;
    public float attackRadius = 1.5f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    private float attackTimer = 0f;

    void Update()
    {
        attackTimer -= Time.deltaTime;

        // Tekan SPACE atau klik kiri untuk menyerang
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            && attackTimer <= 0f)
        {
            Attack();
            attackTimer = attackCooldown;
        }
    }

    void Attack()
    {
        // Deteksi semua enemy dalam radius
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, attackRadius, enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log($"Player menyerang {hit.name}");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}