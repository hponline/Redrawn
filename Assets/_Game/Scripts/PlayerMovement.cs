using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Animator animator;
    PlayerInput playerInput;
    Rigidbody rb;


    [Header("Variables")]
    public float moveSpeed = 5f;
    public float runSpeed = 10f;
    public float rotationSpeed = 1f;
    public float jumpForce = 1f;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayer;

    bool isRunning;
    Vector2 moveInput = Vector2.zero;
    Vector3 moveDir;

    private void Awake()
    {
        playerInput = new PlayerInput();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
    }
    private void OnDisable()
    {
        playerInput.Player.Disable();
    }
    private void Update()
    {
        moveInput = playerInput.Player.Move.ReadValue<Vector2>();
        isRunning = playerInput.Player.Run.IsPressed();

        if (playerInput.Player.Jump.triggered && IsGrounded()) 
            Jump();

        bool moving = moveInput.sqrMagnitude > 0.001f;
        animator.SetBool(GameTags.Player.Player_MOVE_ANIMATION, moving);
        animator.SetBool(GameTags.Player.Player_RUNNING_ANIMATION, moving && isRunning);
    }

    private void FixedUpdate()
    {
        if (moveInput.sqrMagnitude > 0.001f)
            Move();
    }

    public void Move()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);

        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = Camera.main.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        moveDir = (camForward * move.z + camRight * move.x).normalized;

        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        rb.MovePosition(rb.position + moveDir * currentSpeed * Time.fixedDeltaTime);
        //rb.MovePosition(rb.position + move * currentSpeed * Time.fixedDeltaTime);

        //Quaternion targetRot = Quaternion.LookRotation(move);
        //transform.localRotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.fixedDeltaTime * 100f
            );
        }
    }

    #region Jump
    public void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        animator.SetTrigger(GameTags.Player.Player_JUMP_ANIMATION);
    }

    bool IsGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        float maxDistance = groundCheckDistance + 0.1f;
        return Physics.Raycast(origin, Vector3.down, maxDistance, groundLayer);
    }
    #endregion

    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, Vector3.down);
    }
}
