using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// https://github.com/chonky-gator/gator-logic
public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private List<EnemyFactory> enemyTypes = new List<EnemyFactory>();
    [SerializeField] private Transform waveOrigin;
    [SerializeField] private WaveSpawn waves;

    void Start()
    {
        waves = GetComponent<WaveSpawn>();
        SpawnWave(11, 5);
    }

    public void SpawnWave(int waveWidth, int waveHeight)
    {
        for (int i = 0; i < waveHeight; i++)
        {
            
            waves.Initialize(enemyTypes[i / 2]);
            for (int j = 0; j < waveWidth; j++)
            {
                waves.SpawnEnemy(new Vector3(waveOrigin.position.x + (j * 2f), waveOrigin.position.y, waveOrigin.position.z + (i * 2f)));
            }
        }
    }
}
