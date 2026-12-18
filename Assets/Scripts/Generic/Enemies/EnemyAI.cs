using UnityEngine;

public abstract class EnemyAI : MonoBehaviour
{
    protected enum AIState { Idle, Chase, Attack }

    [Header("Movement & Detection")]
    [SerializeField] protected float moveSpeed = 4f;
    [SerializeField] protected float turnSpeed = 8f;
    [SerializeField] protected float detectionRange = 12f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float attackCooldown = 1.5f;

    protected Enemy enemy;
    protected Rigidbody rb;
    protected Transform target;

    private AIState currentState;
    private float attackTimer;

    protected virtual void Awake()
    {
        enemy = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    protected virtual void OnEnable()
    {
        currentState = AIState.Idle;
        attackTimer = 0f;

        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }
    }

    protected virtual void Update()
    {
        if (target == null) return;

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (distanceToTarget <= attackRange)
        {
            currentState = AIState.Attack;
        }
        else if (distanceToTarget <= detectionRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Idle;
        }

        if (currentState == AIState.Attack && attackTimer <= 0f)
        {
            attackTimer = attackCooldown;
            DoAttack();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (target == null) return;

        switch (currentState)
        {
            case AIState.Idle:
                Idle();
                break;

            case AIState.Chase:
                Chase();
                break;

            case AIState.Attack:
                Attack();
                break;
        }
    }

    protected virtual void Idle()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
    }

    protected virtual void Chase()
    {
        Vector3 direction = GetDirectionToTarget();
        FaceDirection(direction);

        Vector3 moveVelocity = direction * moveSpeed;
        rb.linearVelocity = new Vector3(moveVelocity.x, rb.linearVelocity.y, moveVelocity.z);
    }

    protected virtual void Attack()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        FaceDirection(GetDirectionToTarget());
    }

    protected Vector3 GetDirectionToTarget()
    {
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        return dir.normalized;
    }

    protected void FaceDirection(Vector3 Direction)
    {
        if (Direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(Direction);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
    }

    protected abstract void DoAttack();
}
