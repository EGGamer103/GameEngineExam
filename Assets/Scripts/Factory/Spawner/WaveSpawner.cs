using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private List<EnemyFactory> enemyTypes = new List<EnemyFactory>();
    [SerializeField] private Transform waveOrigin;
    [SerializeField] private WaveSpawn waves;

    void Start()
    {
        waves = GetComponent<WaveSpawn>();
        StartCoroutine(SpawnWave(11, 5));
    }

    private IEnumerator SpawnWave(int waveWidth, int waveHeight)
    {
        for (int i = 0; i < waveHeight; i++)
        {
            Debug.Log(Mathf.FloorToInt(i / 2));
            //waves.Initialize(enemyTypes[Mathf.FloorToInt(i/2)]);
            for (int j = 0; j < waveWidth; j++)
            {
                //waves.SpawnEnemy(new Vector3(waveOrigin.position.x * (j * 2.0f), waveOrigin.position.y, waveOrigin.position.z * (i * 2.0f)));
                return null;
            }
        }
        return null;
    }
}
