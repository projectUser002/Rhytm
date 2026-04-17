using UnityEngine;

public class HeroContext : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4.0f;
    [SerializeField] private float jumpForce = 7.5f;
    [SerializeField] private float rollForce = 6.0f;
    [SerializeField] private float rollDuration = 0.57f; // 8/14 ≈ 0.57

    [Header("Sensors")]
    [SerializeField] private Sensor_HeroKnight groundSensor;
    [SerializeField] private Sensor_HeroKnight wallSensorR1;
    [SerializeField] private Sensor_HeroKnight wallSensorR2;
    [SerializeField] private Sensor_HeroKnight wallSensorL1;
    [SerializeField] private Sensor_HeroKnight wallSensorL2;


    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private bool isGrounded = false;
    private bool isWallSliding = false;
    private bool isRolling = false;
    private float rollTimer = 0f;
    private int facingDirection = 1; // 1 - право, -1 - лево
    private float timeSinceAttack = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();


        if (groundSensor == null) groundSensor = transform.Find("GroundSensor")?.GetComponent<Sensor_HeroKnight>();

    }

    private void Update()
    {
        timeSinceAttack += Time.deltaTime;


        if (!isGrounded && groundSensor.State())
        {
            isGrounded = true;
            animator.SetBool("Grounded", true);
        }
        else if (isGrounded && !groundSensor.State())
        {
            isGrounded = false;
            animator.SetBool("Grounded", false);
        }


        isWallSliding = (wallSensorR1.State() && wallSensorR2.State()) ||
                        (wallSensorL1.State() && wallSensorL2.State());
        animator.SetBool("WallSlide", isWallSliding);


        HandleMovement();
        HandleJumpAndRoll();

  
        UpdateAnimatorParams();
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (!isRolling)
        {
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }

        if (moveInput > 0.01f)
        {
            spriteRenderer.flipX = false;
            facingDirection = 1;
        }
        else if (moveInput < -0.01f)
        {
            spriteRenderer.flipX = true;
            facingDirection = -1;
        }
    }

    private void HandleJumpAndRoll()
    {
        if (Input.GetButtonDown("Jump") && isGrounded && !isRolling)
        {
            animator.SetTrigger("Jump");
            isGrounded = false;
            animator.SetBool("Grounded", false);
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            groundSensor.Disable(0.2f);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isRolling && !isWallSliding && isGrounded)
        {
            isRolling = true;
            rollTimer = rollDuration;
            animator.SetTrigger("Roll");
            rb.velocity = new Vector2(facingDirection * rollForce, rb.velocity.y);
        }

        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            if (rollTimer <= 0f)
                isRolling = false;
        }
    }

    private void UpdateAnimatorParams()
    {
        float moveInput = Input.GetAxis("Horizontal");
        bool isMoving = Mathf.Abs(moveInput) > 0.1f;

        animator.SetInteger("AnimState", isMoving ? 1 : 0);
        animator.SetFloat("AirSpeedY", rb.velocity.y);
    }
}