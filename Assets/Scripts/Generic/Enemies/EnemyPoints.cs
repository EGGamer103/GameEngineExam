using UnityEngine;

public class EnemyPoints : MonoBehaviour
{
    [SerializeField] private int pointValue;

    private Enemy enemy;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        enemy.OnDeath += PointsOnDeath;
    }

    private void OnDisable()
    {
        enemy.OnDeath -= PointsOnDeath;
    }

    private void PointsOnDeath()
    {
        ScoreManager.Instance?.AddPoints(pointValue);
    }
}
