using UnityEngine;

public class WaveSpawn : MonoBehaviour
{
    [SerializeField] private IFactory<Enemy> enemyFactory;

    public void Initialize(IFactory<Enemy> factory)
    {
        enemyFactory = factory;
    }

    public void SpawnEnemy(Vector3 Position)
    {
        if (enemyFactory != null)
        {
            Enemy enemy = enemyFactory.create(Position);
        }
        else
        {
            Debug.LogError("Enemy no factory :(");
        }
    }
}
