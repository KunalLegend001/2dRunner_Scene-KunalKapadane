using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 14f;

    private Rigidbody2D rb;
    private PlayerInputHandler input;
    private NetworkPlayer networkPlayer;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
        networkPlayer = GetComponent<NetworkPlayer>();
    }

    private void FixedUpdate()
    {
        if (!networkPlayer.HasStateAuthority())
            return;

        rb.linearVelocity = new Vector2(input.Move.x * moveSpeed, rb.linearVelocity.y);

        if (input.JumpRequested && isGrounded)
        {
            PerformJump();
            input.ConsumeJump();
        }

    }
    private void PerformJump()
    {
        // Reset vertical velocity so jump height is consistent
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        // Apply jump force
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        // Immediately mark as airborne
        isGrounded = false;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.contacts[0].normal.y > 0.5f)
            isGrounded = true;
    }
}
