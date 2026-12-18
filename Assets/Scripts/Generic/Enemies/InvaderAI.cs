using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InvaderAI : Enemy
{
    [SerializeField] public bool movingRight;
    [SerializeField] private float shotDelay;
    [SerializeField] private BulletFactory bulletFactory;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform leftBoundary;
    [SerializeField] private Transform rightBoundary;
    private float moveTimer;
    private float shotTimer;

    private void Awake()
    {
        shotDelay = Random.Range(3f, 5f);
        leftBoundary = GameObject.Find("LeftBoundary").transform;
        rightBoundary = GameObject.Find("RightBoundary").transform;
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
            if (transform.position.x >= rightBoundary.position.x && rightEnemy == null)
            {
                movingRight = false;
                transform.position += Vector3.back * 2;
            }
            if (rightEnemy != null && !rightEnemy.GetComponent<InvaderAI>().movingRight)
            {
                movingRight = false;
                transform.position += Vector3.back * 2;
            }
        }
        else
        {
            transform.position += Vector3.left * 2;
            if (transform.position.x <= leftBoundary.position.x)
            {
                movingRight = true;
                transform.position += Vector3.back * 2;
            }
            if (leftEnemy != null && !leftEnemy.GetComponent<InvaderAI>().movingRight)
            {
                movingRight = false;
                transform.position += Vector3.back * 2;
            }
        }
    }

    void Shoot()
    {
        bulletFactory.create(bulletSpawnPoint.position, Vector3.back);
    }
}
