using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [SerializeField] private AudioClip deathClip;

    private Enemy enemy;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        enemy.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        enemy.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(deathClip);
        }
    }
}
