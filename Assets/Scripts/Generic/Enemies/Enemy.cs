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
    private void Update()
    {
        damageTimer += Time.deltaTime;
        if (damageTimer >= 1f)
        {
            damageTimer -= 1f;
            TakeDamage(10);
        }
    }

    public void Initialize(int maxHealth, GameObject prefab, int speed, int damage)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;

        originPrefab = prefab;
        Speed = speed;
        Damage = damage;
        isDead = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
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

    protected void Move(Vector3 direction)
    {

    }
}
