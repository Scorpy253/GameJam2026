using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    private float spawnInterval = 5f;
    private float baseMulti = 1f;
    private float TotalTime;
    private float timer;
    private float minuteTimer;
    private int EnemyNumber = 1;
    private List<string> enemyElements = new List<string> { "Earth", "Wind", "Fire", "Lightning", "Water" };

    void Update()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;
        timer += Time.deltaTime;
        TotalTime += Time.deltaTime;
        minuteTimer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
        if (minuteTimer >= 60f)
        {
            minuteTimer -= 60f;
            if (spawnInterval > 1f)
                spawnInterval = Mathf.Max(1f, spawnInterval - 0.5f);
            else
                EnemyNumber++;
        }
    }
    void SpawnEnemy()
    {
        for (int i = 0; i < EnemyNumber; i++)
        {
            int enemyType = Random.Range(0, 2);
            string EnemyElem = enemyElements[Random.Range(0, 5)];
            if (TotalTime < 60)
            {
                enemyType = 0;
            }
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject Rand;
            if (enemyType == 0)
            {
                Rand = Resources.Load<GameObject>($"EnemyPrefabs/{EnemyElem}Melee");
            }
            else
            {
                Rand = Resources.Load<GameObject>($"EnemyPrefabs/{EnemyElem}Ranged");
            }
            GameObject obj = Instantiate(Rand, point.position, Quaternion.identity);
            float scale = baseMulti * Mathf.Pow(1.10f, TotalTime / 60f);
            obj.GetComponent<EnemyAI>().spdMulti = scale;
            obj.GetComponent<EnemyAI>().dmgMulti = scale;
            obj.GetComponent<EnemyAI>().hpMulti = scale;
            obj.GetComponent<EnemyAI>().EnemyElement = EnemyElem;
        }
    }
}