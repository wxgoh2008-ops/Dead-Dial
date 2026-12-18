using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movements : MonoBehaviour
{
    [SerializeField] private float MoveSpeed = 5f;
    public bool CanMove = true;
    private Rigidbody2D rb;
    private Vector2 MoveInput; // movement wasd
    private Animator animator;
    public float LastFace_X = 1f; // hold the MC last horizontal
    public Vector2 AimDir { get; private set; } = Vector2.right;

    [SerializeField] private float DashSpeed = 15f;
    [SerializeField] private float DashTime = 0.15f;
    [SerializeField] private float DashCooldown = 1f;
    private bool IsDashing;
    private float DashTimer;
    private float DashCooldownTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // code for not letting MC move
        if (!CanMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

// -----------------------------------------------------------
        DashCooldownTimer -= Time.deltaTime;

        if (IsDashing)
        {
            rb.linearVelocity = AimDir * DashSpeed; // dash in the direction you're facing
            DashTimer -= Time.deltaTime;
            if (DashTimer <= 0f) IsDashing = false;
        }
        else
        {
            rb.linearVelocity = MoveInput * MoveSpeed;
        }
    }

    public void Move(InputAction.CallbackContext context) // Player input. context  hold the input info
    {
        MoveInput = context.ReadValue<Vector2>(); // read the current direction

        animator.SetBool("IsWalking", MoveInput != Vector2.zero);

        // aim direction (8 way)
        if (MoveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(MoveInput.y, MoveInput.x) * Mathf.Rad2Deg; 
            float snapped = Mathf.Round(angle / 45f) * 45f; // make it diagonal
            AimDir = new Vector2(Mathf.Cos(snapped * Mathf.Deg2Rad), Mathf.Sin(snapped * Mathf.Deg2Rad));
        }

        if (MoveInput.x != 0) LastFace_X = Mathf.Sign(MoveInput.x);

        animator.SetFloat("Input_X", LastFace_X);
        animator.SetFloat("Input_Y", 0f);
        animator.SetFloat("LastInput_X", LastFace_X);
        animator.SetFloat("LastInput_Y", 0f);
    }
    public void Dash(InputAction.CallbackContext context)
    {
        if (!CanMove) return;

        if (context.performed && DashCooldownTimer <= 0f && !IsDashing)
        {
            IsDashing = true;
            DashTimer = DashTime;
            DashCooldownTimer = DashCooldown;
            animator.SetTrigger("Dashing");
        }
    }
}
