using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movements : MonoBehaviour
{
    [SerializeField] private float MoveSpeed = 5f; 

    private Rigidbody2D rb;
    private Vector2 MoveInput; // movement wasd
    private Animator animator;
    public float LastFace_X = 1f; // hold the MC last horizontal
    public Vector2 AimDir { get; private set; } = Vector2.right;

    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashTime = 0.15f;
    [SerializeField] private float dashCooldown = 1f;
    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        dashCooldownTimer -= Time.deltaTime;

        if (isDashing)
        {
            rb.linearVelocity = AimDir * dashSpeed; // dash in the direction you're facing
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) isDashing = false;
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
        if (context.performed && dashCooldownTimer <= 0f && !isDashing)
        {
            isDashing = true;
            dashTimer = dashTime;
            dashCooldownTimer = dashCooldown;
            animator.SetTrigger("Dashing");
        }
    }
}
