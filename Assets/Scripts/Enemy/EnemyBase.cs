using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public int health = 2;
    private Animator enemy_Anim;

    private void Awake()
    {
        enemy_Anim = GetComponent<Animator>();
    }

    public Rigidbody2D rb; // Assign in Inspector
    public Transform player; // Assign the player's transform in Inspector
    public float knockbackForce = 2f; // Adjustable force
    private bool IsDead = false;

    public void TakeDamage(int dmg)
    {
        if (IsDead) return;
           
        health -= dmg;
        enemy_Anim.SetTrigger("Hurt");

        // Apply knockback
        Vector2 knockbackDir = (transform.position - player.position).normalized; // Direction from player to enemy
        rb.linearVelocity = Vector2.zero; // Reset current velocity for consistent knockback
        rb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
        if (health <= 0)
        {
            enemy_Anim.SetTrigger("Dead");
            Invoke("Dead", 2f);
            IsDead = true;
   
        }

    }
    public void Dead()
    {
        

        gameObject.SetActive(false);
    

    }

}
