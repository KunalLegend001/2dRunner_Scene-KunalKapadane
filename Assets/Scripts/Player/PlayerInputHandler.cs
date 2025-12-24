using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 Move { get; private set; }
    public bool JumpRequested { get; private set; }
    public bool AttackRequested { get; private set; }

    private InputSystem_Actions input;
    private NetworkPlayer networkPlayer;

    private void Awake()
    {
        input = new InputSystem_Actions();
        networkPlayer = GetComponent<NetworkPlayer>();
    }

    private void OnEnable()
    {
        if (!networkPlayer.HasInputAuthority())
            return;

        // PC / Controller Input
        if (!PlatformUtils.IsMobile)
        {
            input.Player.Enable();

            input.Player.Move.performed += ctx => Move = ctx.ReadValue<Vector2>();
            input.Player.Move.canceled += _ => Move = Vector2.zero;

            input.Player.Jump.performed += _ => JumpRequested = true;
            input.Player.Attack.performed += _ => AttackRequested = true;
        }
    }

    private void OnDisable()
    {
        if (networkPlayer.HasInputAuthority() && !PlatformUtils.IsMobile)
            input.Player.Disable();
    }

    // ======================
    // 🔹 MOBILE UI METHODS
    // ======================

    public void MobileMoveLeft(bool pressed)
    {
        if (!networkPlayer.HasInputAuthority()) return;
        Move = pressed ? Vector2.left : Vector2.zero;
    }

    public void MobileMoveRight(bool pressed)
    {
        if (!networkPlayer.HasInputAuthority()) return;
        Move = pressed ? Vector2.right : Vector2.zero;
    }

    public void MobileJump()
    {
        if (!networkPlayer.HasInputAuthority()) return;
        JumpRequested = true;
    }

    public void MobileAttack()
    {
        if (!networkPlayer.HasInputAuthority()) return;
        AttackRequested = true;
    }

    // ======================
    // 🔹 CONSUME METHODS
    // ======================

    public void ConsumeJump()
    {
        JumpRequested = false;
    }

    public void ConsumeAttack()
    {
        AttackRequested = false;
    }
}
