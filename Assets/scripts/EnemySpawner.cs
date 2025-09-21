using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public int enemiesPerWave = 100;
    public float spawnRadius = 10f;
    public float spawnInterval = 0.5f;

    private List<GameObject> enemyPool = new List<GameObject>();
    private int poolSize = 120;
    private int currentWave = 0;

    void Start()
    {
        // Initialize pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, Vector3.zero, Quaternion.identity);
            enemy.SetActive(false);
            enemyPool.Add(enemy);
        }
        StartCoroutine(SpawnWaveCoroutine(enemiesPerWave));
    }

    public IEnumerator SpawnWaveCoroutine(int enemyCount)
    {
        currentWave++;
        int spawned = 0;
        enemiesPerWave = enemyCount;
        while (spawned < enemiesPerWave)
        {
            SpawnEnemy();
            spawned++;
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void SpawnWave(int enemyCount)
    {
        StartCoroutine(SpawnWaveCoroutine(enemyCount));
    }

    void SpawnEnemy()
    {
        GameObject enemy = GetPooledEnemy();
        if (enemy != null && player != null)
        {
            Vector2 spawnPos = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnRadius;
            enemy.transform.position = new Vector3(spawnPos.x, spawnPos.y, 0);
            enemy.SetActive(true);
        }
    }

    GameObject GetPooledEnemy()
    {
        for (int i = enemyPool.Count - 1; i >= 0; i--)
        {
            GameObject enemy = enemyPool[i];
            
            // Check if the enemy object has been destroyed
            if (enemy == null)
            {
                // Remove destroyed objects from pool and recreate them
                enemyPool.RemoveAt(i);
                GameObject newEnemy = Instantiate(enemyPrefab, Vector3.zero, Quaternion.identity);
                newEnemy.SetActive(false);
                enemyPool.Add(newEnemy);
                continue;
            }
            
            // Return the first inactive enemy
            if (!enemy.activeInHierarchy)
            {
                return enemy;
            }
        }
        
        return null; // Pool exhausted
    }
}