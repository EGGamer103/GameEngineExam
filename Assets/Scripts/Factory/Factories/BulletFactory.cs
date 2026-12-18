using UnityEngine;

[CreateAssetMenu(fileName = "BulletFactory", menuName = "Factories/BulletFactory")]
public class BulletFactory : ScriptableObject, IFactory<Bullet>
{
    [SerializeField] private Bullet bulletPrefab;

    [Header("Bullet Properties")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private int damage = 10;

    public Bullet create(Vector3 position)
    {
        return create(position, Vector3.forward);
    }

    public Bullet create(Vector3 position, Vector3 direction)
    {
        Quaternion rotation;
        //if (direction.sqrMagnitude > 0.001f)
        //{
        //    rotation = Quaternion.LookRotation(direction);
        //}
        //else
        //{
            rotation = Quaternion.identity;
        //}

        Bullet instance = PoolManager.Instance.Spawn(bulletPrefab, position, rotation);
        instance.Initialize(direction, speed, lifetime, damage, bulletPrefab.gameObject);
        return instance;
    }
}
