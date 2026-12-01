using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public abstract class ArenaBase : ArenaEffectBase
{
    protected const float MapScanRadius = 100f;
    protected const float BuffTriggerTime = 30f;
    protected const float EnrageScanInterval = 1f;
    protected const float HealthMultiplier = 3f;
    protected const float DamageMultiplier = 2f;
    protected const float SizeIncrease = 0.5f;

    private static readonly Color EnrageLightColor = new Color(1f, 0.05f, 0.05f, 1f);
    private const float EnrageLightIntensity = 3.2f;
    private const float EnrageLightInnerRadius = 1.1f;
    private const float EnrageLightRadius = 2.0f;

    protected abstract SpellsList.Element ArenaElement { get; }

    private float stayTimer;
    private float scanTimer;
    private bool isArenaEnraged;
    private LayerMask enemyLayer;
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    public override void OnArenaEnter()
    {
        enemyLayer = LayerMask.GetMask("Enemies");
        stayTimer = 0f;
        scanTimer = 0f;
        isArenaEnraged = false;
    }

    protected virtual void Update()
    {
        if (!isArenaEnraged)
        {
            stayTimer += Time.deltaTime;
            if (stayTimer >= BuffTriggerTime)
            {
                isArenaEnraged = true;
                scanTimer = 0f;
                TriggerElementalEnrage();
            }
            return;
        }

        scanTimer += Time.deltaTime;
        if (scanTimer >= EnrageScanInterval)
        {
            scanTimer = 0f;
            TriggerElementalEnrage();
        }
    }

    protected T RegisterSpawned<T>(T obj) where T : Component
    {
        if (obj != null)
            spawnedObjects.Add(obj.gameObject);
        return obj;
    }

    protected GameObject RegisterSpawned(GameObject obj)
    {
        if (obj != null)
            spawnedObjects.Add(obj);
        return obj;
    }

    protected Vector2 GetRandomArenaPoint(float halfWidth = 12f, float halfHeight = 7f)
    {
        return new Vector2(UnityEngine.Random.Range(-halfWidth, halfWidth), UnityEngine.Random.Range(-halfHeight, halfHeight));
    }

    private void TriggerElementalEnrage()
    {
        string targetElement = ArenaElement.ToString();
        Collider2D[] hits = Physics2D.OverlapCircleAll(Vector2.zero, MapScanRadius, enemyLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null || !hits[i].TryGetComponent(out EnemyAI ai)) continue;
            if (ai.IsEnraged) continue;
            if (!string.Equals(ai.EnemyElement, targetElement, StringComparison.OrdinalIgnoreCase)) continue;

            ai.Enrage(HealthMultiplier, DamageMultiplier, SizeIncrease);
            AttachEnrageLight(ai.transform);
        }
    }

    private void AttachEnrageLight(Transform target)
    {
        Light2D existing = target.GetComponentInChildren<Light2D>();
        if (existing == null)
        {
            GameObject lightObj = new GameObject("EnrageRedLight");
            lightObj.transform.SetParent(target, false);
            existing = lightObj.AddComponent<Light2D>();
            existing.lightType = Light2D.LightType.Point;
        }

        existing.color = EnrageLightColor;
        existing.intensity = EnrageLightIntensity;
        existing.pointLightInnerRadius = EnrageLightInnerRadius;
        existing.pointLightOuterRadius = EnrageLightRadius;
        existing.falloffIntensity = 0.25f;
    }

    public override void OnArenaExit()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
                Destroy(spawnedObjects[i]);
        }
        spawnedObjects.Clear();
    }
}