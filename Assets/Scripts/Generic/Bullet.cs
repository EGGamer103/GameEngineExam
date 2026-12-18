using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed { get; set; }
    private float lifetime { get; set; }
    private int damage { get; set; }

    private GameObject originPrefab;
    private Rigidbody rb;
    private float timer;
    private bool isDespawned;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Initialize(Vector3 dir, float speed, float lifetime, int damage, GameObject prefab)
    {
        this.speed = speed;
        this.lifetime = lifetime;
        this.damage = damage;
        this.originPrefab = prefab;

        timer = 0f;
        isDespawned = false;
        Vector3 forwardDir = dir.normalized;
        transform.forward = forwardDir;

        if (rb != null)
        {
            rb.angularVelocity = Vector3.zero;
            rb.linearVelocity = forwardDir * this.speed;
        }
    }
    public void Update() 
    {
        if (isDespawned) return;
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            Despawn();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDespawned) return;
        if (collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.TakeDamage(damage);
        }
        Despawn();
    }
    private void Despawn()
    {
        if (isDespawned) return;
        isDespawned = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (PoolManager.Instance != null && originPrefab != null)
        {
            PoolManager.Instance.Despawn(originPrefab, gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
