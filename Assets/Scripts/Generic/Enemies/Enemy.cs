using System;
using UnityEngine;
using UnityEngine.Pool;


public abstract class Enemy : MonoBehaviour
{
    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }

    public int Speed { get; private set; }
    public int Damage { get; private set; }
    public int points { get; private set; }

    protected Enemy leftEnemy;
    protected Enemy rightEnemy;

    public event Action OnDeath;

    private GameObject originPrefab;
    private bool isDead;

    private float damageTimer;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    //remember to remove this tomorrow

    public void Initialize(int maxHealth, GameObject prefab, int speed, int damage)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;

        originPrefab = prefab;
        Speed = speed;
        Damage = damage;
        isDead = false;

        if (Physics.Raycast(transform.position, Vector3.left, out RaycastHit hitInfoLeft))
        {
            leftEnemy = hitInfoLeft.collider.GetComponent<Enemy>();
        }
        if (Physics.Raycast(transform.position, Vector3.right, out RaycastHit hitInfoRight))
        {
            rightEnemy = hitInfoRight.collider.GetComponent<Enemy>();
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        Debug.Log($"Enemy initialized with MaxHealth: {MaxHealth}, Speed: {Speed}, Damage: {Damage}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        OnDeath?.Invoke();

        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.Despawn(originPrefab, gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
