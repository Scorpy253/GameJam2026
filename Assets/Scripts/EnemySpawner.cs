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
    private List<string> enemyElements = new List<string> {"Earth","Wind","Fire","Lightning","Water"};
    void Start()
    { 

    }
    void Update()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;
        timer += Time.deltaTime;
        TotalTime += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
        if(TotalTime%60 == 0 && spawnInterval!=1f)
        {
            spawnInterval -= 0.5f;
        }
    }
    void SpawnEnemy()
    {
        int enemyType = Random.Range(0, 2);
        string EnemyElem = enemyElements[Random.Range(0, 5)];
        if (TotalTime < 60)
        {
            enemyType = 0;
        }
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject Rand;
        if(enemyType == 0)
        {
            Rand = Resources.Load<GameObject>($"EnemyPrefabs/{EnemyElem}Melee");
        }
        else
        {
            Rand = Resources.Load<GameObject>($"EnemyPrefabs/{EnemyElem}Ranged");
        }
        GameObject obj = Instantiate(Rand, point.position, Quaternion.identity);
        obj.GetComponent<EnemyAI>().spdMulti = baseMulti * Mathf.Pow(1.10f, TotalTime / 60f);
        obj.GetComponent<EnemyAI>().dmgMulti = baseMulti * Mathf.Pow(1.10f, TotalTime / 60f);
        obj.GetComponent<EnemyAI>().hpMulti = baseMulti * Mathf.Pow(1.10f, TotalTime / 60f);
        obj.GetComponent<EnemyAI>().EnemyElement = EnemyElem;
    }
}