using UnityEngine;
using DG.Tweening;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [Range(0.1f, 10f)]
    [SerializeField] private float mouseSensitivity = 2f;

    [Header("Commands")]
    private MoveCommand moveCommand;
    private JumpCommand jumpCommand;
    private LookCommand lookCommand;
    private ShootCommand shootCommand;

    [Header("Gun")]
    [SerializeField] private BulletFactory bulletFactory;
    [SerializeField] private Transform shootOrigin;

    private void Awake()
    {
        moveCommand = new MoveCommand(moveSpeed);
        jumpCommand = new JumpCommand();
        lookCommand = new LookCommand(mouseSensitivity);
        shootCommand = new ShootCommand(bulletFactory, shootOrigin, Camera.main);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
        lookCommand.LookInput = new Vector2(mouseX, mouseY);
        lookCommand.Execute(gameObject);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpCommand?.Execute(gameObject);
        }
        if (Input.GetMouseButtonDown(0))
        {
            shootCommand?.Execute(gameObject);
            transform.DOComplete(gameObject);
            transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 10, 1f);
        }
    }

    private void FixedUpdate()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveCommand.Direction = new Vector3(horizontal, 0f, vertical);
        moveCommand.Execute(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            CameraShake.Instance.Shake(0.2f, 0.3f, 20);
        }
    }
}

