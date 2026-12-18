using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InvaderAI : Enemy
{
    [SerializeField] private bool movingRight;
    [SerializeField] private float shotDelay;
    [SerializeField] private BulletFactory bulletFactory;
    [SerializeField] private Transform bulletSpawnPoint;
    private float moveTimer;
    private float shotTimer;

    private void Awake()
    {
        shotDelay = Random.Range(3f, 5f);
    }
    // Update is called once per frame
    void Update()
    {
        moveTimer += Time.deltaTime;
        Debug.Log(moveTimer);
        Debug.Log(Speed);
        if (moveTimer >= Speed)
        {
            move();
            moveTimer = 0f;
        }
        if (shotTimer >= shotDelay)
        {
            Shoot();
            shotTimer = 0f;
            shotDelay = Random.Range(3f, 5f);
        }
        else
        {
            shotTimer += Time.deltaTime;
        }
    }

    void move()
    {
        if (movingRight)
        {
            transform.position += Vector3.right * 2;
        }
        else
        {
            transform.position += Vector3.left * 2;
        }
    }

    void Shoot()
    {
        bulletFactory.create(bulletSpawnPoint.position, Vector3.back);
    }
}
