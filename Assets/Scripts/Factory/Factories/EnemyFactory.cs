using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "EnemyFactory", menuName = "Factories/EnemyFactory")]
public class EnemyFactory : ScriptableObject, IFactory<Enemy>
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private int startingHealth = 50;
    [SerializeField] private int speed = 5;
    [SerializeField] private int damage = 10;

    public Enemy create(Vector3 position)
    {
        Enemy instance = PoolManager.Instance.Spawn(enemyPrefab, position, Quaternion.identity);
        instance.Initialize(startingHealth, enemyPrefab.gameObject, speed, damage);
        return instance;
    }
}
