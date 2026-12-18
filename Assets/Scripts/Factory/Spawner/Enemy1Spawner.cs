using UnityEngine;

public class Enemy1Spawner : MonoBehaviour
{
    [SerializeField] private EnemyFactory test;
    [SerializeField] private IFactory<Enemy> enemyFactory;

    //remember to remove this tomorrow
    private void Awake()
    {
        Initialize(test);
    }
    private void Update()
    {
        
        SpawnEnemy(new Vector3(0, 2, 0));
        
    }

    public void Initialize(IFactory<Enemy> factory)
    {
        enemyFactory = factory;
    }

    public void SpawnEnemy(Vector3 position)
    {
        if (enemyFactory != null)
        {
            Enemy enemy = enemyFactory.create(position);
        }
        else
        {
            Debug.LogError("Enemy factory is not initializedno factory :(");
        }
    }
}
