using System.Collections.Generic;
using UnityEngine;

public class EarthArena : ArenaBase
{
    protected override SpellsList.Element ArenaElement => SpellsList.Element.Earth;

    private const float SpawnInterval = 5f;
    private const int MaxPillars = 6;
    private const float PillarDuration = 16f;
    private const float SafePlayerRadius = 2.2f;

    private float spawnTimer;
    private GameObject pillarPrefab;
    private Transform playerRef;

    private struct ActivePillar
    {
        public GameObject obj;
        public float timer;
    }

    private readonly List<ActivePillar> pillars = new List<ActivePillar>();

    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        pillarPrefab = Resources.Load<GameObject>("ArenaHazards/EarthPillar");
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerRef = playerObj.transform;
        spawnTimer = 1f;
    }

    protected override void Update()
    {
        base.Update();

        for (int i = pillars.Count - 1; i >= 0; i--)
        {
            ActivePillar p = pillars[i];
            if (p.obj == null)
            {
                pillars.RemoveAt(i);
                continue;
            }

            p.timer -= Time.deltaTime;
            if (p.timer <= 0f)
            {
                Destroy(p.obj);
                pillars.RemoveAt(i);
            }
            else
            {
                pillars[i] = p;
            }
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            spawnTimer = SpawnInterval;
            if (pillars.Count < MaxPillars && pillarPrefab != null)
            {
                Vector2 pos = GetValidSpawnPoint();
                GameObject pillar = RegisterSpawned(Instantiate(pillarPrefab, pos, Quaternion.identity));
                pillars.Add(new ActivePillar { obj = pillar, timer = PillarDuration });
            }
        }
    }

    private Vector2 GetValidSpawnPoint()
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector2 candidate = GetRandomArenaPoint();
            if (playerRef == null || Vector2.Distance(candidate, playerRef.position) >= SafePlayerRadius)
                return candidate;
        }
        return GetRandomArenaPoint();
    }

    public override void OnArenaExit()
    {
        pillars.Clear();
        base.OnArenaExit();
    }
}