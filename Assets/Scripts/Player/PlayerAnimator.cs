using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private PlayerInputHandler input;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float horizontal = rb.linearVelocity.x;

        // 🔹 Movement parameters
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
        animator.SetBool("IsGrounded", Mathf.Abs(rb.linearVelocity.y) < 0.1f);

        // 🔹 Sprite flip (visual only)
        if (horizontal > 0.01f)
            spriteRenderer.flipX = false;
        else if (horizontal < -0.01f)
            spriteRenderer.flipX = true;

        // 🔹 Attack animation trigger
        if (input.AttackRequested)
        {
            animator.SetTrigger("Attack");
            input.ConsumeAttack(); // consume once
        }

        // 🔹 Jump animation trigger (optional but recommended)
        if (input.JumpRequested)
        {
            animator.SetTrigger("Jump");
            // Do NOT consume jump here — movement script will do it
        }
    }
}
