using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.2f;

    [Header("Gravity Fix")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [Header("Camera Settings")]
    [SerializeField] private ThirdPersonCamera thirdPersonCamera;
    [SerializeField] private float turnSmoothSpeed = 12f;

    private Rigidbody rb;
    private CapsuleCollider col;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        rb.freezeRotation = true;
    }
    private void FixedUpdate()
    {
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector3.up * (Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime);
        }
        else if (rb.linearVelocity.y > 0f && !Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity += Vector3.up * (Physics.gravity.y * (lowJumpMultiplier - 1f) * Time.fixedDeltaTime);
        }
    }
    public void Jump()
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    public void Look(Vector2 delta)
    {
        if (thirdPersonCamera != null)
        {
            thirdPersonCamera.AddLookInput(delta);
        }
    }

    private bool IsGrounded()
    {
        float sphereRadius = col.radius * 0.9f;
        Vector3 origin = transform.position + col.center;
        float distance = (col.height * 0.5f) - sphereRadius + groundCheckDistance;

        return Physics.SphereCast(origin, sphereRadius, Vector3.down, out _, distance, groundLayer);
    }
    public void Move(Vector3 inputDirection, float moveSpeed)
    {
        if (thirdPersonCamera == null) return;

        Vector3 clampedInput = Vector3.ClampMagnitude(inputDirection, 1f);
        Vector3 moveDir = (thirdPersonCamera.FlatForward * clampedInput.z) +
                          (thirdPersonCamera.FlatRight * clampedInput.x);

        rb.linearVelocity = new Vector3(moveDir.x * moveSpeed, rb.linearVelocity.y, moveDir.z * moveSpeed);

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSmoothSpeed * Time.fixedDeltaTime));
        }
    }
}

